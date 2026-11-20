using System;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: InjectParity <Assembly-CSharp.dll> <ParityAgent.dll>");
            return 2;
        }
        string asmPath = Path.GetFullPath(args[0]);
        string agentPath = Path.GetFullPath(args[1]);
        string managedDir = Path.GetDirectoryName(asmPath)!;

        var resolver = new DefaultAssemblyResolver();
        resolver.AddSearchDirectory(managedDir);

        byte[] asmBytes = File.ReadAllBytes(asmPath);
        using var asmStream = new MemoryStream(asmBytes);
        using var target = AssemblyDefinition.ReadAssembly(asmStream, new ReaderParameters { AssemblyResolver = resolver });
        using var agent = AssemblyDefinition.ReadAssembly(agentPath, new ReaderParameters { AssemblyResolver = resolver });

        TypeDefinition? bootstrapType = target.MainModule.Types.FirstOrDefault(t => t.Name == "Bootstrap");
        MethodDefinition? startMethod = bootstrapType?.Methods.FirstOrDefault(m => m.Name == "Start");
        if (startMethod == null)
        {
            Console.Error.WriteLine("Could not find Bootstrap.Start()");
            return 3;
        }

        TypeDefinition? bridgeType = agent.MainModule.Types.FirstOrDefault(t => t.Name == "ParityBridge");
        MethodDefinition? bridgeBoot = bridgeType?.Methods.FirstOrDefault(m => m.Name == "Bootstrap");
        if (bridgeBoot == null)
        {
            Console.Error.WriteLine("Could not find ParityBridge.Bootstrap()");
            return 4;
        }

        bool alreadyHooked = startMethod.Body.Instructions.Any(ins =>
            ins.OpCode == OpCodes.Call &&
            ins.Operand is MethodReference mr &&
            mr.DeclaringType.Name == "ParityBridge" &&
            mr.Name == "Bootstrap");

        if (!alreadyHooked)
        {
            MethodReference importedBoot = target.MainModule.ImportReference(bridgeBoot);
            ILProcessor il = startMethod.Body.GetILProcessor();
            Instruction first = startMethod.Body.Instructions[0];
            il.InsertBefore(first, il.Create(OpCodes.Call, importedBoot));
            target.Write(asmPath);
            Console.WriteLine("Injected ParityBridge.Bootstrap() into " + asmPath);
        }
        else
        {
            Console.WriteLine("Already injected: " + asmPath);
        }
        return 0;
    }
}

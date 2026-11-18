using UnityEngine;

internal static class _0024BurstDirectCallInitializer
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	private static void Initialize()
	{
		// Burst direct-call wrappers now invoke their managed Burst paths directly;
		// Unity Burst ILPP regenerates direct-call initializers on compile.
	}
}

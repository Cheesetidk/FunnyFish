using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class WebPortBuildTools
{
	private const string GuidMapJsonPath = @"C:\Users\Kamran Oliver\.gemini\antigravity\brain\fb105f1f-7fa2-4cac-ba84-d3f7d38f975b\scratch\addressable_guid_map.json";
	private const string FallbackMapAssetPath = "Assets/Resources/AddressableFallbackMap.asset";
	private const string WebBuildOutputDir = @"c:\Users\Kamran Oliver\Documents\dev\ultrakill-web\web-build";

	private static readonly Regex JsonStringPairRegex = new Regex(
		"\"((?:\\\\.|[^\"\\\\])*)\"\\s*:\\s*\"((?:\\\\.|[^\"\\\\])*)\"",
		RegexOptions.CultureInvariant);

	[MenuItem("ULTRAKILL Web/Rebuild Addressable Fallback Map")]
	public static void RebuildFallbackMap()
	{
		if (!File.Exists(GuidMapJsonPath))
		{
			throw new FileNotFoundException("Addressable GUID map JSON not found.", GuidMapJsonPath);
		}

		string json = File.ReadAllText(GuidMapJsonPath);
		Dictionary<string, string> keyToRelPath = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		MatchCollection matches = JsonStringPairRegex.Matches(json);
		foreach (Match match in matches)
		{
			string key = UnescapeJsonString(match.Groups[1].Value);
			string relPath = UnescapeJsonString(match.Groups[2].Value);
			if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(relPath))
			{
				keyToRelPath[key] = relPath;
			}
		}

		keyToRelPath["Bonus Ghost"] = "BonusGhost.prefab";
		keyToRelPath["Assets/Prefabs/Attacks and Projectiles/GasolineProjectile.prefab"] = "GasolineProjectile.prefab";

		List<AddressableFallbackMap.Entry> entries = new List<AddressableFallbackMap.Entry>(keyToRelPath.Count);
		int missingCount = 0;

		foreach (KeyValuePair<string, string> kvp in keyToRelPath.OrderBy(p => p.Key, StringComparer.Ordinal))
		{
			string normalizedRel = kvp.Value.Replace('\\', '/').TrimStart('/');
			string assetPath = normalizedRel.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)
				? normalizedRel
				: "Assets/" + normalizedRel;

			UnityEngine.Object asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
			if (asset == null)
			{
				Debug.LogWarning($"[WebPortBuildTools] Failed to load asset at '{assetPath}' for key '{kvp.Key}'.");
				missingCount++;
				continue;
			}

			entries.Add(new AddressableFallbackMap.Entry
			{
				key = kvp.Key,
				asset = asset
			});
		}

		if (!AssetDatabase.IsValidFolder("Assets/Resources"))
		{
			AssetDatabase.CreateFolder("Assets", "Resources");
		}

		AddressableFallbackMap map = AssetDatabase.LoadAssetAtPath<AddressableFallbackMap>(FallbackMapAssetPath);
		if (map == null)
		{
			map = ScriptableObject.CreateInstance<AddressableFallbackMap>();
			map.entries = entries;
			map.RebuildMap();
			AssetDatabase.CreateAsset(map, FallbackMapAssetPath);
		}
		else
		{
			map.entries.Clear();
			map.entries.AddRange(entries);
			map.RebuildMap();
			EditorUtility.SetDirty(map);
		}

		AssetDatabase.SaveAssets();
		AssetDatabase.Refresh();
		Debug.Log($"[WebPortBuildTools] Rebuilt '{FallbackMapAssetPath}' with {map.entries.Count} entries ({missingCount} missing).");
	}

	private static string GetOutputDir()
	{
		string explicitDir = Environment.GetEnvironmentVariable("UK_OUTPUT_DIR");
		if (!string.IsNullOrWhiteSpace(explicitDir))
		{
			return explicitDir.Trim();
		}
		string chapter = Environment.GetEnvironmentVariable("UK_CHAPTER");
		if (!string.IsNullOrWhiteSpace(chapter))
		{
			return Path.Combine(WebBuildOutputDir, chapter.Trim());
		}
		return WebBuildOutputDir;
	}

	[MenuItem("ULTRAKILL Web/Build WebGL")]
	private static void BuildWebGLFromMenu()
	{
		BuildWebGLInternal();
	}

	public static void BuildWebGL()
	{
		BuildResult result = BuildResult.Failed;
		try
		{
			result = BuildWebGLInternal();
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			EditorApplication.Exit(1);
			return;
		}

		EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
	}

	private static BuildResult BuildWebGLInternal()
	{
		RebuildFallbackMap();

		if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
		{
			EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
		}

		PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
		PlayerSettings.WebGL.decompressionFallback = false;
		PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
		PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
		PlayerSettings.WebGL.memorySize = 256;
		PlayerSettings.WebGL.initialMemorySize = 256;
		PlayerSettings.WebGL.maximumMemorySize = 2048;
		PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric;
		PlayerSettings.WebGL.threadsSupport = false;
		PlayerSettings.WebGL.dataCaching = true;
		PlayerSettings.WebGL.template = "PROJECT:ULTRAKILL";

		PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
		PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
		AssetDatabase.SaveAssets();

		string[] scenes = EditorBuildSettings.scenes
			.Where(s => s != null && s.enabled && !string.IsNullOrEmpty(s.path))
			.Select(s => s.path)
			.ToArray();

		if (scenes.Length == 0)
		{
			Debug.LogError("[WebPortBuildTools] No enabled scenes found in EditorBuildSettings.scenes.");
			return BuildResult.Failed;
		}

		string outDir = GetOutputDir();
		Directory.CreateDirectory(outDir);

		BuildPlayerOptions buildOptions = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = outDir,
			target = BuildTarget.WebGL,
			options = Environment.GetEnvironmentVariable("UK_DEVBUILD") == "1" ? BuildOptions.Development : BuildOptions.None
		};

		Debug.Log($"[WebPortBuildTools] Building WebGL player ({scenes.Length} scenes) to '{outDir}'...");
		BuildReport report = BuildPipeline.BuildPlayer(buildOptions);

		if (report == null)
		{
			Debug.LogError("[WebPortBuildTools] BuildPipeline.BuildPlayer returned a null BuildReport.");
			return BuildResult.Failed;
		}

		if (report.steps != null)
		{
			foreach (BuildStep step in report.steps)
			{
				foreach (BuildStepMessage msg in step.messages)
				{
					if (msg.type == LogType.Error || msg.type == LogType.Exception || msg.type == LogType.Assert)
					{
						Debug.LogError($"[WebGL Build][{step.name}] {msg.content}");
					}
					else if (msg.type == LogType.Warning)
					{
						Debug.LogWarning($"[WebGL Build][{step.name}] {msg.content}");
					}
				}
			}
		}

		BuildSummary summary = report.summary;
		Debug.Log($"[WebGL Build] Result={summary.result}, Errors={summary.totalErrors}, Warnings={summary.totalWarnings}, Size={summary.totalSize} bytes, Time={summary.totalTime}, Output={summary.outputPath}");
		if (summary.result == BuildResult.Succeeded)
		{
			PatchWebGLFrameworkJs(outDir);
			SplitLargeBuildArtifacts(outDir);
		}
		return summary.result;
	}

	private const int ChunkSizeBytes = 20 * 1024 * 1024; // 20 MiB (under Cloudflare Pages 25 MiB limit)

	private static void SplitLargeBuildArtifacts(string outputDir)
	{
		string buildDir = Path.Combine(outputDir, "Build");
		if (!Directory.Exists(buildDir))
		{
			return;
		}

		string dataFile = Directory.GetFiles(buildDir, "*.data")
			.FirstOrDefault(p => !p.Contains(".part", StringComparison.OrdinalIgnoreCase));
		string wasmFile = Directory.GetFiles(buildDir, "*.wasm")
			.FirstOrDefault(p => !p.Contains(".part", StringComparison.OrdinalIgnoreCase));

		var entries = new List<string>();
		if (!string.IsNullOrEmpty(dataFile))
		{
			entries.Add(WriteChunkEntryJson("data", dataFile));
		}
		if (!string.IsNullOrEmpty(wasmFile))
		{
			entries.Add(WriteChunkEntryJson("wasm", wasmFile));
		}

		if (entries.Count == 0)
		{
			return;
		}

		var sb = new StringBuilder();
		sb.Append("{\n");
		sb.Append($"  \"chunkBytes\": {ChunkSizeBytes},\n");
		sb.Append(string.Join(",\n", entries));
		sb.Append("\n}\n");

		string manifestPath = Path.Combine(buildDir, "chunks.json");
		File.WriteAllText(manifestPath, sb.ToString(), new UTF8Encoding(false));
		Debug.Log($"[WebPortBuildTools] Wrote chunk manifest '{manifestPath}'.");
	}

	private static string WriteChunkEntryJson(string kind, string filePath)
	{
		string dir = Path.GetDirectoryName(filePath);
		string name = Path.GetFileName(filePath);
		foreach (string stale in Directory.GetFiles(dir, name + ".part*"))
		{
			File.Delete(stale);
		}

		long totalSize = new FileInfo(filePath).Length;
		var parts = new List<string>();
		byte[] buffer = new byte[ChunkSizeBytes];
		string hashHex;

		using (var sha = SHA256.Create())
		using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			int partIdx = 0;
			int read;
			while ((read = fs.Read(buffer, 0, buffer.Length)) > 0)
			{
				sha.TransformBlock(buffer, 0, read, null, 0);
				string partName = $"{name}.part{partIdx}";
				string partPath = Path.Combine(dir, partName);
				using (var outStream = new FileStream(partPath, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					outStream.Write(buffer, 0, read);
				}
				parts.Add(partName);
				partIdx++;
			}
			sha.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
			hashHex = BitConverter.ToString(sha.Hash).Replace("-", "").ToLowerInvariant().Substring(0, 24);
		}

		string partsJson = string.Join(", ", parts.Select(p => $"\"{EscapeJson(p)}\""));
		return $"  \"{kind}\": {{\n    \"file\": \"{EscapeJson(name)}\",\n    \"size\": {totalSize},\n    \"hash\": \"{hashHex}\",\n    \"parts\": [{partsJson}]\n  }}";
	}

	private static string EscapeJson(string s)
	{
		return (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static void PatchWebGLFrameworkJs(string outputDir)
	{
		string buildDir = Path.Combine(outputDir, "Build");
		if (!Directory.Exists(buildDir))
		{
			return;
		}
		foreach (string frameworkPath in Directory.GetFiles(buildDir, "*.framework.js"))
		{
			string content = File.ReadAllText(frameworkPath);
			string target = "function _JS_Sound_SetPitch(channelInstance, v)\n  {\n  \tif (WEBAudio.audioWebEnabled == 0)\n  \t\treturn;";
			string targetCrlf = target.Replace("\n", "\r\n");
			string guard = "\n  \tif (!isFinite(v)) v = 1;\n  \telse if (v < 0) v = 0;\n  \telse if (v > 0 && v < 0.0625) v = 0;\n  \telse if (v > 16) v = 16;";
			string patched = content;
			if (patched.Contains(targetCrlf))
			{
				patched = patched.Replace(targetCrlf, targetCrlf + guard.Replace("\n", "\r\n"));
			}
			else if (patched.Contains(target))
			{
				patched = patched.Replace(target, target + guard);
			}
			else
			{
				patched = Regex.Replace(
					patched,
					@"(function _JS_Sound_SetPitch\(channelInstance,\s*v\)\s*\{)",
					"$1 if(!isFinite(v))v=1;else if(v<0)v=0;else if(v>0&&v<0.0625)v=0;else if(v>16)v=16;");
			}
			string clipTarget = "this.source.start(startTime,startOffset);";
			string clipGuard = "startTime=Number.isFinite(startTime)?startTime:0;startOffset=(Number.isFinite(startOffset)&&startOffset>=0)?startOffset:0;this.source.start(startTime,startOffset);";
			if (patched.Contains(clipTarget))
			{
				patched = patched.Replace(clipTarget, clipGuard);
			}
			if (patched != content)
			{
				File.WriteAllText(frameworkPath, patched);
				Debug.Log($"[WebPortBuildTools] Patched _JS_Sound_SetPitch clamp in '{frameworkPath}'.");
			}
		}
	}

	private static string UnescapeJsonString(string input)
	{
		if (string.IsNullOrEmpty(input) || input.IndexOf('\\') < 0)
		{
			return input;
		}

		return Regex.Replace(input, @"\\([""\\/bfnrt]|u[0-9a-fA-F]{4})", match =>
		{
			string seq = match.Groups[1].Value;
			switch (seq[0])
			{
				case '"': return "\"";
				case '\\': return "\\";
				case '/': return "/";
				case 'b': return "\b";
				case 'f': return "\f";
				case 'n': return "\n";
				case 'r': return "\r";
				case 't': return "\t";
				case 'u': return ((char)Convert.ToInt32(seq.Substring(1), 16)).ToString();
				default: return match.Value;
			}
		});
	}
}

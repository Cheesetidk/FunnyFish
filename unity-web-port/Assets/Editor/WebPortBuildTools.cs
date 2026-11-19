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
	private const string WebVideoManifestAssetPath = "Assets/Resources/WebAvailableVideos.txt";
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
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			Debug.Log($"[WebPortBuildTools] Created '{FallbackMapAssetPath}' with {map.entries.Count} entries ({missingCount} missing).");
			return;
		}

		bool changed = map.entries == null || map.entries.Count != entries.Count;
		if (!changed)
		{
			for (int i = 0; i < entries.Count; i++)
			{
				if (map.entries[i].key != entries[i].key || map.entries[i].asset != entries[i].asset)
				{
					changed = true;
					break;
				}
			}
		}

		if (changed)
		{
			map.entries = entries;
			map.RebuildMap();
			EditorUtility.SetDirty(map);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			Debug.Log($"[WebPortBuildTools] Rebuilt '{FallbackMapAssetPath}' with {map.entries.Count} entries ({missingCount} missing).");
		}
		else
		{
			Debug.Log($"[WebPortBuildTools] '{FallbackMapAssetPath}' already up-to-date ({map.entries.Count} entries, {missingCount} missing); skipping save/refresh.");
		}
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

	public static void SyncWebVideoManifest()
	{
		string videosDir = Path.Combine(Application.streamingAssetsPath, "Videos");
		List<string> files = new List<string>();
		if (Directory.Exists(videosDir))
		{
			foreach (string f in Directory.GetFiles(videosDir, "*", SearchOption.AllDirectories))
			{
				if (f.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
				files.Add(Path.GetRelativePath(videosDir, f).Replace('\\', '/'));
			}
			files.Sort(StringComparer.OrdinalIgnoreCase);
		}
		string content = string.Join("\n", files);
		Directory.CreateDirectory(Path.GetDirectoryName(WebVideoManifestAssetPath));
		if (!File.Exists(WebVideoManifestAssetPath) || File.ReadAllText(WebVideoManifestAssetPath) != content)
		{
			File.WriteAllText(WebVideoManifestAssetPath, content, new UTF8Encoding(false));
			AssetDatabase.ImportAsset(WebVideoManifestAssetPath);
			Debug.Log($"[WebPortBuildTools] Updated '{WebVideoManifestAssetPath}' ({files.Count} videos).");
		}
	}

	public static void SyncFallbackMapOnly()
	{
		try
		{
			SyncWebVideoManifest();
			RebuildFallbackMap();
			EditorApplication.Exit(0);
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			EditorApplication.Exit(1);
		}
	}

	private static void ApplyWebGLCodeOptimization(bool fastBuild)
	{
		string requested = Environment.GetEnvironmentVariable("UK_CODE_OPT");
		if (string.IsNullOrWhiteSpace(requested))
		{
			requested = "BuildTimes";
		}

		try
		{
			Type ubsType = Type.GetType("UnityEditor.WebGL.UserBuildSettings, UnityEditor.WebGL.Extensions");
			Type optEnum = Type.GetType("UnityEditor.WebGL.WasmCodeOptimization, UnityEditor.WebGL.Extensions");
			var prop = ubsType?.GetProperty("codeOptimization");
			if (prop != null && optEnum != null)
			{
				object val = Enum.Parse(optEnum, requested, ignoreCase: true);
				object current = prop.GetValue(null);
				if (!Equals(current, val))
				{
					prop.SetValue(null, val);
					Debug.Log($"[WebPortBuildTools] Set WebGL codeOptimization = {val}.");
				}
				return;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[WebPortBuildTools] Could not set WebGL codeOptimization='{requested}': {ex.Message}");
		}

		EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", requested);
	}

	private static BuildResult BuildWebGLInternal()
	{
		if (Environment.GetEnvironmentVariable("UK_SKIP_FALLBACK_REBUILD") != "1")
		{
			SyncWebVideoManifest();
			if (File.Exists(GuidMapJsonPath))
			{
				RebuildFallbackMap();
			}
		}

		bool fastBuild = Environment.GetEnvironmentVariable("UK_FAST_BUILD") == "1";

		if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
		{
			EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
		}

		ApplyWebGLCodeOptimization(fastBuild);

		bool settingsDirty = false;
		if (PlayerSettings.WebGL.compressionFormat != WebGLCompressionFormat.Disabled) { PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled; settingsDirty = true; }
		if (PlayerSettings.WebGL.decompressionFallback) { PlayerSettings.WebGL.decompressionFallback = false; settingsDirty = true; }
		if (PlayerSettings.WebGL.exceptionSupport != WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly) { PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly; settingsDirty = true; }
		if (PlayerSettings.WebGL.linkerTarget != WebGLLinkerTarget.Wasm) { PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm; settingsDirty = true; }
		if (PlayerSettings.WebGL.memorySize != 256) { PlayerSettings.WebGL.memorySize = 256; settingsDirty = true; }
		if (PlayerSettings.WebGL.initialMemorySize != 256) { PlayerSettings.WebGL.initialMemorySize = 256; settingsDirty = true; }
		if (PlayerSettings.WebGL.maximumMemorySize != 2048) { PlayerSettings.WebGL.maximumMemorySize = 2048; settingsDirty = true; }
		if (PlayerSettings.WebGL.memoryGrowthMode != WebGLMemoryGrowthMode.Geometric) { PlayerSettings.WebGL.memoryGrowthMode = WebGLMemoryGrowthMode.Geometric; settingsDirty = true; }
		if (PlayerSettings.WebGL.threadsSupport) { PlayerSettings.WebGL.threadsSupport = false; settingsDirty = true; }
		if (!PlayerSettings.WebGL.dataCaching) { PlayerSettings.WebGL.dataCaching = true; settingsDirty = true; }
		if (PlayerSettings.WebGL.template != "PROJECT:ULTRAKILL") { PlayerSettings.WebGL.template = "PROJECT:ULTRAKILL"; settingsDirty = true; }

		if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.WebGL))
		{
			PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
			settingsDirty = true;
		}
		var currentApis = PlayerSettings.GetGraphicsAPIs(BuildTarget.WebGL);
		if (currentApis.Length != 1 || currentApis[0] != GraphicsDeviceType.OpenGLES3)
		{
			PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });
			settingsDirty = true;
		}
		if (settingsDirty)
		{
			AssetDatabase.SaveAssets();
		}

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

		BuildOptions options = Environment.GetEnvironmentVariable("UK_BUILD_LZMA") == "1"
			? BuildOptions.None
			: BuildOptions.CompressWithLz4;
		if (Environment.GetEnvironmentVariable("UK_DEVBUILD") == "1")
		{
			options |= BuildOptions.Development;
		}

		BuildPlayerOptions buildOptions = new BuildPlayerOptions
		{
			scenes = scenes,
			locationPathName = outDir,
			target = BuildTarget.WebGL,
			options = options
		};

		Debug.Log($"[WebPortBuildTools] Building WebGL player ({scenes.Length} scenes, options={options}) to '{outDir}'...");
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
			if (Environment.GetEnvironmentVariable("UK_SKIP_CSHARP_SPLIT") != "1")
			{
				SplitLargeBuildArtifacts(outDir);
			}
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
			if (!patched.Contains("v<0.0625") && !patched.Contains("v < 0.0625"))
			{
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
			}
			string clipTarget = "this.source.start(startTime,startOffset);";
			string clipGuard = "startTime=Number.isFinite(startTime)?startTime:0;startOffset=(Number.isFinite(startOffset)&&startOffset>=0)?startOffset:0;this.source.start(startTime,startOffset);";
			if (!patched.Contains("Number.isFinite(startOffset)") && patched.Contains(clipTarget))
			{
				patched = patched.Replace(clipTarget, clipGuard);
			}
			string mediaReleaseTarget = "soundClip.release=function(){if(!this.mediaElement){return}this.mediaElement.src=\"\";URL.revokeObjectURL(this.url);delete this.mediaElement;delete this.url};";
			string mediaReleaseGuard = "soundClip.release=function(){if(!this.mediaElement){return}try{this.mediaElement.pause();this.mediaElement.removeAttribute(\"src\");this.mediaElement.load();}catch(_){}var _ukUrl=this.url;if(_ukUrl){setTimeout(function(){try{URL.revokeObjectURL(_ukUrl);}catch(_){}},5000);}delete this.mediaElement;delete this.url};";
			if (patched.Contains(mediaReleaseTarget))
			{
				patched = patched.Replace(mediaReleaseTarget, mediaReleaseGuard);
			}
			string mediaPlayTarget = "source.playPromise=source.mediaElement.play();if(source.playPromise){source.playPromise.then(";
			string mediaPlayGuard = "source.playPromise=source.mediaElement.play();if(source.playPromise){source.playPromise.catch(function(){});source.playPromise.then(";
			if (!patched.Contains("source.playPromise.catch") && patched.Contains(mediaPlayTarget))
			{
				patched = patched.Replace(mediaPlayTarget, mediaPlayGuard);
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

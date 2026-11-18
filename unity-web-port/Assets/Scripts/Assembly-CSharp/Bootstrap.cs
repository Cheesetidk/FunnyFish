using UnityEngine;
using UnityEngine.AddressableAssets;

public class Bootstrap : MonoBehaviour
{
	private void Start()
	{
#if UNITY_WEBGL
		Debug.Log("[WebGL] Bootstrap starting (AddressableFallbackMap + Build Settings scenes)");
#else
		Debug.Log(Addressables.RuntimePath);
#endif
		if (!Debug.isDebugBuild)
		{
			Debug.Log("Disabling all non-error console messages!");
			Debug.unityLogger.filterLogType = LogType.Error;
		}
		GameBuildSettings instance = GameBuildSettings.GetInstance();
#if UNITY_WEBGL
		string webglScene = null;
		try
		{
			string url = Application.absoluteURL ?? "";
			int qi = url.IndexOf("scene=", System.StringComparison.OrdinalIgnoreCase);
			if (qi >= 0)
			{
				int start = qi + 6;
				int end = url.IndexOfAny(new[] { '&', '#' }, start);
				webglScene = (end < 0) ? url.Substring(start) : url.Substring(start, end - start);
				webglScene = System.Uri.UnescapeDataString(webglScene);
			}
		}
		catch { }
		if (!string.IsNullOrEmpty(webglScene))
		{
			Debug.Log("[WebGL] Scene override: " + webglScene);
			SceneHelper.LoadScene(webglScene, noBlocker: true);
			return;
		}
#endif
		if (!instance.noTutorial && (!GameProgressSaver.GetTutorial() || !GameProgressSaver.GetIntro()))
		{
			MonoSingleton<PrefsManager>.Instance.SetInt("weapon.arm0", 1);
			SceneHelper.LoadScene("Tutorial", noBlocker: true);
		}
		else if (instance.startScene != null)
		{
			SceneHelper.LoadScene(instance.startScene, noBlocker: true);
		}
		else
		{
			SceneHelper.LoadScene("Intro", noBlocker: true);
		}
	}
}

using UnityEngine;

public class InitGame : MonoBehaviour
{
	public static bool hasInitialized;

	private void Awake()
	{
		if (!hasInitialized)
		{
#if !UNITY_WEBGL || UNITY_EDITOR
			int intLocal = MonoSingleton<PrefsManager>.Instance.GetIntLocal("resolutionWidth", -1);
			int intLocal2 = MonoSingleton<PrefsManager>.Instance.GetIntLocal("resolutionHeight", -1);
			bool boolLocal = MonoSingleton<PrefsManager>.Instance.GetBoolLocal("fullscreen");
			if (intLocal != -1 && intLocal2 != -1)
			{
				Screen.SetResolution(intLocal, intLocal2, boolLocal);
			}
			else
			{
				Resolution currentResolution = Screen.currentResolution;
				Screen.SetResolution(currentResolution.width, currentResolution.height, boolLocal);
			}
#endif
			hasInitialized = true;
		}
	}
}

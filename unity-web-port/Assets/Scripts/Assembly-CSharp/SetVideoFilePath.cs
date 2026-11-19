using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class SetVideoFilePath : MonoBehaviour
{
	[SerializeField]
	private string videoName;

#if UNITY_WEBGL && !UNITY_EDITOR
	private static HashSet<string> s_availableVideos;

	private static bool IsVideoBundled(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (s_availableVideos == null)
		{
			s_availableVideos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			TextAsset manifest = Resources.Load<TextAsset>("WebAvailableVideos");
			if (manifest != null && !string.IsNullOrEmpty(manifest.text))
			{
				foreach (string line in manifest.text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
				{
					string trimmed = line.Trim().Replace('\\', '/');
					if (!string.IsNullOrEmpty(trimmed))
					{
						s_availableVideos.Add(trimmed);
					}
				}
			}
		}
		return s_availableVideos.Contains(name.Replace('\\', '/'));
	}
#endif

	private void OnEnable()
	{
		if (!SceneHelper.IsPlayingCustom)
		{
			VideoPlayer component = GetComponent<VideoPlayer>();
			if (component == null)
			{
				return;
			}
#if UNITY_WEBGL && !UNITY_EDITOR
			if (!IsVideoBundled(videoName))
			{
				component.enabled = false;
				return;
			}
			component.url = Application.streamingAssetsPath.TrimEnd('/') + "/Videos/" + videoName;
#else
			component.url = "file://" + Path.Combine(Application.streamingAssetsPath, "Videos", videoName);
#endif
		}
	}
}

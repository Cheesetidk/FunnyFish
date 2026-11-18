using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.SceneManagement;
using plog;

namespace GameConsole.Commands
{
	public class Scenes : ICommand, IConsoleLogger
	{
		public Logger Log { get; } = new Logger("Scenes");

		public string Name => "Scenes";

		public string Description => "Lists all scenes.";

		public string Command => "scenes";

		public void Execute(Console con, string[] args)
		{
			if (con.CheatBlocker())
			{
				return;
			}
			Log.Info("<b>Available Scenes:</b>");
#if UNITY_WEBGL
			int sceneCount = SceneManager.sceneCountInBuildSettings;
			for (int i = 0; i < sceneCount; i++)
			{
				string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
				string text = scenePath;
				if (scenePath.StartsWith("Assets/Scenes/"))
				{
					text = scenePath.Substring(14);
				}
				if (text.EndsWith(".unity"))
				{
					text = text.Substring(0, text.Length - 6);
				}
				Log.Info(text + " [<color=orange>" + scenePath + "</color>]");
			}
#else
			foreach (IResourceLocation item in Addressables.LoadResourceLocationsAsync("Assets/Scenes").WaitForCompletion())
			{
				string text = item.InternalId;
				if (item.InternalId.StartsWith("Assets/Scenes/"))
				{
					text = item.InternalId.Substring(14);
				}
				if (item.InternalId.EndsWith(".unity"))
				{
					text = text.Substring(0, text.Length - 6);
				}
				Log.Info(text + " [<color=orange>" + item.InternalId + "</color>]");
			}
#endif
		}
	}
}

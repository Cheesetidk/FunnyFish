using UnityEngine;

namespace Unity.Services.Analytics.Internal
{
	internal class PlayerPrefsPersistence : IPersistence
	{
		public void SaveValue(string key, int value)
		{
			PlayerPrefs.SetInt(key, value);
			PlayerPrefs.Save();
		}

		public int LoadValue(string key)
		{
			if (PlayerPrefs.HasKey(key))
			{
				return PlayerPrefs.GetInt(key);
			}
			return 0;
		}
	}
}

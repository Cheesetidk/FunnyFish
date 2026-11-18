using System;
using Unity.Services.Core.Device.Internal;
using UnityEngine;

namespace Unity.Services.Analytics
{
	internal class InternalNewPlayerHelper
	{
		private const string k_UnityAnalyticsInstallationIdKey = "UnityAnalyticsInstallationId";

		internal IInstallationId InstallId { get; }

		internal InternalNewPlayerHelper(IInstallationId installId)
		{
			InstallId = installId ?? throw new ArgumentNullException("Did not get IInstallationId provider from Unity Services Core.");
		}

		internal bool IsNewPlayer()
		{
			string orCreateIdentifier = InstallId.GetOrCreateIdentifier();
			string text = ReadAnalyticsIdentifier();
			if (string.IsNullOrEmpty(text) || text != orCreateIdentifier)
			{
				WriteAnalyticsIdentifierToFile(orCreateIdentifier);
				return true;
			}
			return false;
		}

		internal string ReadAnalyticsIdentifier()
		{
			return PlayerPrefs.GetString("UnityAnalyticsInstallationId");
		}

		internal void WriteAnalyticsIdentifierToFile(string identifier)
		{
			PlayerPrefs.SetString("UnityAnalyticsInstallationId", identifier);
			PlayerPrefs.Save();
		}
	}
}

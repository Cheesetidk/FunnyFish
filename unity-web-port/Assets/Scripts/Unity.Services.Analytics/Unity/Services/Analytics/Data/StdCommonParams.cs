using Unity.Services.Analytics.Internal;

namespace Unity.Services.Analytics.Data
{
	internal class StdCommonParams
	{
		internal string GameStoreID { get; set; }

		internal string GameBundleID { get; set; }

		internal string Platform { get; set; }

		internal string UasUserID { get; set; }

		internal string Idfv { get; set; }

		internal double? DeviceVolume { get; set; }

		internal double? BatteryLoad { get; set; }

		internal string BuildGuuid { get; set; }

		internal string ClientVersion { get; set; }

		internal string UserCountry { get; set; }

		internal string ProjectID { get; set; }

		internal void SerializeCommonEventParams(ref IBuffer buf, string callingMethodIdentifier)
		{
			if (!string.IsNullOrEmpty(GameStoreID))
			{
				buf.PushString(GameStoreID, "gameStoreID");
			}
			if (!string.IsNullOrEmpty(GameBundleID))
			{
				buf.PushString(GameBundleID, "gameBundleID");
			}
			if (!string.IsNullOrEmpty(Platform))
			{
				buf.PushString(Platform, "platform");
			}
			if (!string.IsNullOrEmpty(Idfv))
			{
				buf.PushString(Idfv, "idfv");
			}
			if (!string.IsNullOrEmpty(UasUserID))
			{
				buf.PushString(UasUserID, "uasUserID");
			}
			if (!string.IsNullOrEmpty(BuildGuuid))
			{
				buf.PushString(BuildGuuid, "buildGUUID");
			}
			if (!string.IsNullOrEmpty(ClientVersion))
			{
				buf.PushString(ClientVersion, "clientVersion");
			}
			if (!string.IsNullOrEmpty(UserCountry))
			{
				buf.PushString(UserCountry, "userCountry");
			}
			if (DeviceVolume.HasValue)
			{
				buf.PushDouble(DeviceVolume.Value, "deviceVolume");
			}
			if (BatteryLoad.HasValue)
			{
				buf.PushDouble(BatteryLoad.Value, "batteryLoad");
			}
			if (!string.IsNullOrEmpty(ProjectID))
			{
				buf.PushString(ProjectID, "projectID");
			}
			buf.PushString(callingMethodIdentifier, "sdkMethod");
		}
	}
}

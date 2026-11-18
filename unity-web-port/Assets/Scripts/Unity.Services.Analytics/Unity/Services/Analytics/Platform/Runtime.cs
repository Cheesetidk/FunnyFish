using UnityEngine;

namespace Unity.Services.Analytics.Platform
{
	public static class Runtime
	{
		public static string Name()
		{
			return GetPlatform().ToString();
		}

		private static UA2PlatformCode GetPlatform()
		{
			switch (Application.platform)
			{
			case RuntimePlatform.OSXEditor:
			case RuntimePlatform.OSXPlayer:
				return UA2PlatformCode.MAC_CLIENT;
			case RuntimePlatform.WindowsPlayer:
			case RuntimePlatform.WindowsEditor:
			case RuntimePlatform.LinuxPlayer:
			case RuntimePlatform.LinuxEditor:
				return UA2PlatformCode.PC_CLIENT;
			case RuntimePlatform.IPhonePlayer:
				return UA2PlatformCode.IOS;
			case RuntimePlatform.Android:
				return UA2PlatformCode.ANDROID;
			case RuntimePlatform.WebGLPlayer:
				return UA2PlatformCode.WEB;
			case RuntimePlatform.MetroPlayerX86:
			case RuntimePlatform.MetroPlayerX64:
			case RuntimePlatform.MetroPlayerARM:
				if (SystemInfo.deviceType != DeviceType.Handheld)
				{
					return UA2PlatformCode.PC_CLIENT;
				}
				return UA2PlatformCode.WINDOWS_MOBILE;
			case RuntimePlatform.PS4:
				return UA2PlatformCode.PS4;
			case RuntimePlatform.XboxOne:
				return UA2PlatformCode.XBOXONE;
			case RuntimePlatform.tvOS:
				return UA2PlatformCode.IOS_TV;
			case RuntimePlatform.Switch:
				return UA2PlatformCode.SWITCH;
			default:
				return UA2PlatformCode.UNKNOWN;
			}
		}
	}
}

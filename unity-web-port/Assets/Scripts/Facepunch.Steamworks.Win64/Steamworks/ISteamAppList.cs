using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	internal class ISteamAppList : SteamInterface
	{
		internal ISteamAppList(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamAppList_v001();
#else
		internal static IntPtr SteamAPI_SteamAppList_v001() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamAppList_v001();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamAppList_GetNumInstalledApps")]
		private static extern uint _GetNumInstalledApps(IntPtr self);
#else
		private static uint _GetNumInstalledApps(IntPtr self) => default;
#endif

		internal uint GetNumInstalledApps()
		{
			return _GetNumInstalledApps(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamAppList_GetInstalledApps")]
		private static extern uint _GetInstalledApps(IntPtr self, [In][Out] AppId[] pvecAppID, uint unMaxAppIDs);
#else
		private static uint _GetInstalledApps(IntPtr self, AppId[] pvecAppID, uint unMaxAppIDs) => default;
#endif

		internal uint GetInstalledApps([In][Out] AppId[] pvecAppID, uint unMaxAppIDs)
		{
			return _GetInstalledApps(Self, pvecAppID, unMaxAppIDs);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamAppList_GetAppName")]
		private static extern int _GetAppName(IntPtr self, AppId nAppID, IntPtr pchName, int cchNameMax);
#else
		private static int _GetAppName(IntPtr self, AppId nAppID, IntPtr pchName, int cchNameMax) => default;
#endif

		internal int GetAppName(AppId nAppID, out string pchName)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			int result = _GetAppName(Self, nAppID, m, 32768);
			pchName = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamAppList_GetAppInstallDir")]
		private static extern int _GetAppInstallDir(IntPtr self, AppId nAppID, IntPtr pchDirectory, int cchNameMax);
#else
		private static int _GetAppInstallDir(IntPtr self, AppId nAppID, IntPtr pchDirectory, int cchNameMax) => default;
#endif

		internal int GetAppInstallDir(AppId nAppID, out string pchDirectory)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			int result = _GetAppInstallDir(Self, nAppID, m, 32768);
			pchDirectory = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamAppList_GetAppBuildId")]
		private static extern int _GetAppBuildId(IntPtr self, AppId nAppID);
#else
		private static int _GetAppBuildId(IntPtr self, AppId nAppID) => default;
#endif

		internal int GetAppBuildId(AppId nAppID)
		{
			return _GetAppBuildId(Self, nAppID);
		}
	}
}

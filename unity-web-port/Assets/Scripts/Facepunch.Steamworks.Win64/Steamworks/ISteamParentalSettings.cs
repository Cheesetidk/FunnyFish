using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	internal class ISteamParentalSettings : SteamInterface
	{
		internal ISteamParentalSettings(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamParentalSettings_v001();
#else
		internal static IntPtr SteamAPI_SteamParentalSettings_v001() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamParentalSettings_v001();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsParentalLockEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsParentalLockEnabled(IntPtr self);
#else
		private static bool _BIsParentalLockEnabled(IntPtr self) => default;
#endif

		internal bool BIsParentalLockEnabled()
		{
			return _BIsParentalLockEnabled(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsParentalLockLocked")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsParentalLockLocked(IntPtr self);
#else
		private static bool _BIsParentalLockLocked(IntPtr self) => default;
#endif

		internal bool BIsParentalLockLocked()
		{
			return _BIsParentalLockLocked(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsAppBlocked")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsAppBlocked(IntPtr self, AppId nAppID);
#else
		private static bool _BIsAppBlocked(IntPtr self, AppId nAppID) => default;
#endif

		internal bool BIsAppBlocked(AppId nAppID)
		{
			return _BIsAppBlocked(Self, nAppID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsAppInBlockList")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsAppInBlockList(IntPtr self, AppId nAppID);
#else
		private static bool _BIsAppInBlockList(IntPtr self, AppId nAppID) => default;
#endif

		internal bool BIsAppInBlockList(AppId nAppID)
		{
			return _BIsAppInBlockList(Self, nAppID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsFeatureBlocked")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsFeatureBlocked(IntPtr self, ParentalFeature eFeature);
#else
		private static bool _BIsFeatureBlocked(IntPtr self, ParentalFeature eFeature) => default;
#endif

		internal bool BIsFeatureBlocked(ParentalFeature eFeature)
		{
			return _BIsFeatureBlocked(Self, eFeature);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamParentalSettings_BIsFeatureInBlockList")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsFeatureInBlockList(IntPtr self, ParentalFeature eFeature);
#else
		private static bool _BIsFeatureInBlockList(IntPtr self, ParentalFeature eFeature) => default;
#endif

		internal bool BIsFeatureInBlockList(ParentalFeature eFeature)
		{
			return _BIsFeatureInBlockList(Self, eFeature);
		}
	}
}

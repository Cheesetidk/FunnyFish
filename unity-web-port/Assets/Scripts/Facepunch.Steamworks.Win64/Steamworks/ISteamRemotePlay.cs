using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamRemotePlay : SteamInterface
	{
		internal ISteamRemotePlay(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamRemotePlay_v001();
#else
		internal static IntPtr SteamAPI_SteamRemotePlay_v001() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamRemotePlay_v001();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_GetSessionCount")]
		private static extern uint _GetSessionCount(IntPtr self);
#else
		private static uint _GetSessionCount(IntPtr self) => default;
#endif

		internal uint GetSessionCount()
		{
			return _GetSessionCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_GetSessionID")]
		private static extern RemotePlaySessionID_t _GetSessionID(IntPtr self, int iSessionIndex);
#else
		private static RemotePlaySessionID_t _GetSessionID(IntPtr self, int iSessionIndex) => default;
#endif

		internal RemotePlaySessionID_t GetSessionID(int iSessionIndex)
		{
			return _GetSessionID(Self, iSessionIndex);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_GetSessionSteamID")]
		private static extern SteamId _GetSessionSteamID(IntPtr self, RemotePlaySessionID_t unSessionID);
#else
		private static SteamId _GetSessionSteamID(IntPtr self, RemotePlaySessionID_t unSessionID) => default;
#endif

		internal SteamId GetSessionSteamID(RemotePlaySessionID_t unSessionID)
		{
			return _GetSessionSteamID(Self, unSessionID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_GetSessionClientName")]
		private static extern Utf8StringPointer _GetSessionClientName(IntPtr self, RemotePlaySessionID_t unSessionID);
#else
		private static Utf8StringPointer _GetSessionClientName(IntPtr self, RemotePlaySessionID_t unSessionID) => default;
#endif

		internal string GetSessionClientName(RemotePlaySessionID_t unSessionID)
		{
			return _GetSessionClientName(Self, unSessionID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_GetSessionClientFormFactor")]
		private static extern SteamDeviceFormFactor _GetSessionClientFormFactor(IntPtr self, RemotePlaySessionID_t unSessionID);
#else
		private static SteamDeviceFormFactor _GetSessionClientFormFactor(IntPtr self, RemotePlaySessionID_t unSessionID) => default;
#endif

		internal SteamDeviceFormFactor GetSessionClientFormFactor(RemotePlaySessionID_t unSessionID)
		{
			return _GetSessionClientFormFactor(Self, unSessionID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_BGetSessionClientResolution")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BGetSessionClientResolution(IntPtr self, RemotePlaySessionID_t unSessionID, ref int pnResolutionX, ref int pnResolutionY);
#else
		private static bool _BGetSessionClientResolution(IntPtr self, RemotePlaySessionID_t unSessionID, ref int pnResolutionX, ref int pnResolutionY) => default;
#endif

		internal bool BGetSessionClientResolution(RemotePlaySessionID_t unSessionID, ref int pnResolutionX, ref int pnResolutionY)
		{
			return _BGetSessionClientResolution(Self, unSessionID, ref pnResolutionX, ref pnResolutionY);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamRemotePlay_BSendRemotePlayTogetherInvite")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BSendRemotePlayTogetherInvite(IntPtr self, SteamId steamIDFriend);
#else
		private static bool _BSendRemotePlayTogetherInvite(IntPtr self, SteamId steamIDFriend) => default;
#endif

		internal bool BSendRemotePlayTogetherInvite(SteamId steamIDFriend)
		{
			return _BSendRemotePlayTogetherInvite(Self, steamIDFriend);
		}
	}
}

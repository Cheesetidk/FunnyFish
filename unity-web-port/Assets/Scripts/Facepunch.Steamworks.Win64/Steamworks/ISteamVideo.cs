using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	internal class ISteamVideo : SteamInterface
	{
		internal ISteamVideo(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamVideo_v002();
#else
		internal static IntPtr SteamAPI_SteamVideo_v002() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamVideo_v002();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamVideo_GetVideoURL")]
		private static extern void _GetVideoURL(IntPtr self, AppId unVideoAppID);
#else
		private static void _GetVideoURL(IntPtr self, AppId unVideoAppID) { }
#endif

		internal void GetVideoURL(AppId unVideoAppID)
		{
			_GetVideoURL(Self, unVideoAppID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamVideo_IsBroadcasting")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsBroadcasting(IntPtr self, ref int pnNumViewers);
#else
		private static bool _IsBroadcasting(IntPtr self, ref int pnNumViewers) => default;
#endif

		internal bool IsBroadcasting(ref int pnNumViewers)
		{
			return _IsBroadcasting(Self, ref pnNumViewers);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamVideo_GetOPFSettings")]
		private static extern void _GetOPFSettings(IntPtr self, AppId unVideoAppID);
#else
		private static void _GetOPFSettings(IntPtr self, AppId unVideoAppID) { }
#endif

		internal void GetOPFSettings(AppId unVideoAppID)
		{
			_GetOPFSettings(Self, unVideoAppID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamVideo_GetOPFStringForApp")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetOPFStringForApp(IntPtr self, AppId unVideoAppID, IntPtr pchBuffer, ref int pnBufferSize);
#else
		private static bool _GetOPFStringForApp(IntPtr self, AppId unVideoAppID, IntPtr pchBuffer, ref int pnBufferSize) => default;
#endif

		internal bool GetOPFStringForApp(AppId unVideoAppID, out string pchBuffer, ref int pnBufferSize)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			bool result = _GetOPFStringForApp(Self, unVideoAppID, m, ref pnBufferSize);
			pchBuffer = Helpers.MemoryToString(m);
			return result;
		}
	}
}

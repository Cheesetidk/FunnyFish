using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamNetworkingFakeUDPPort : SteamInterface
	{
		internal ISteamNetworkingFakeUDPPort(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingFakeUDPPort_DestroyFakeUDPPort")]
		private static extern void _DestroyFakeUDPPort(IntPtr self);
#else
		private static void _DestroyFakeUDPPort(IntPtr self) { }
#endif

		internal void DestroyFakeUDPPort()
		{
			_DestroyFakeUDPPort(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingFakeUDPPort_SendMessageToFakeIP")]
		private static extern Result _SendMessageToFakeIP(IntPtr self, ref NetAddress remoteAddress, IntPtr pData, uint cbData, int nSendFlags);
#else
		private static Result _SendMessageToFakeIP(IntPtr self, ref NetAddress remoteAddress, IntPtr pData, uint cbData, int nSendFlags) => default;
#endif

		internal Result SendMessageToFakeIP(ref NetAddress remoteAddress, IntPtr pData, uint cbData, int nSendFlags)
		{
			return _SendMessageToFakeIP(Self, ref remoteAddress, pData, cbData, nSendFlags);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingFakeUDPPort_ReceiveMessages")]
		private static extern int _ReceiveMessages(IntPtr self, IntPtr ppOutMessages, int nMaxMessages);
#else
		private static int _ReceiveMessages(IntPtr self, IntPtr ppOutMessages, int nMaxMessages) => default;
#endif

		internal int ReceiveMessages(IntPtr ppOutMessages, int nMaxMessages)
		{
			return _ReceiveMessages(Self, ppOutMessages, nMaxMessages);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingFakeUDPPort_ScheduleCleanup")]
		private static extern void _ScheduleCleanup(IntPtr self, ref NetAddress remoteAddress);
#else
		private static void _ScheduleCleanup(IntPtr self, ref NetAddress remoteAddress) { }
#endif

		internal void ScheduleCleanup(ref NetAddress remoteAddress)
		{
			_ScheduleCleanup(Self, ref remoteAddress);
		}
	}
}

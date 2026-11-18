using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamMatchmakingPingResponse : SteamInterface
	{
		internal ISteamMatchmakingPingResponse(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingPingResponse_ServerResponded")]
		private static extern void _ServerResponded(IntPtr self, ref gameserveritem_t server);
#else
		private static void _ServerResponded(IntPtr self, ref gameserveritem_t server) { }
#endif

		internal void ServerResponded(ref gameserveritem_t server)
		{
			_ServerResponded(Self, ref server);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingPingResponse_ServerFailedToRespond")]
		private static extern void _ServerFailedToRespond(IntPtr self);
#else
		private static void _ServerFailedToRespond(IntPtr self) { }
#endif

		internal void ServerFailedToRespond()
		{
			_ServerFailedToRespond(Self);
		}
	}
}

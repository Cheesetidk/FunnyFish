using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamMatchmakingServers : SteamInterface
	{
		internal ISteamMatchmakingServers(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamMatchmakingServers_v002();
#else
		internal static IntPtr SteamAPI_SteamMatchmakingServers_v002() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamMatchmakingServers_v002();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestInternetServerList")]
		private static extern HServerListRequest _RequestInternetServerList(IntPtr self, AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestInternetServerList(IntPtr self, AppId iApp, ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestInternetServerList(AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse)
		{
			return _RequestInternetServerList(Self, iApp, ref ppchFilters, nFilters, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestLANServerList")]
		private static extern HServerListRequest _RequestLANServerList(IntPtr self, AppId iApp, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestLANServerList(IntPtr self, AppId iApp, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestLANServerList(AppId iApp, IntPtr pRequestServersResponse)
		{
			return _RequestLANServerList(Self, iApp, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestFriendsServerList")]
		private static extern HServerListRequest _RequestFriendsServerList(IntPtr self, AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestFriendsServerList(IntPtr self, AppId iApp, ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestFriendsServerList(AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse)
		{
			return _RequestFriendsServerList(Self, iApp, ref ppchFilters, nFilters, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestFavoritesServerList")]
		private static extern HServerListRequest _RequestFavoritesServerList(IntPtr self, AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestFavoritesServerList(IntPtr self, AppId iApp, ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestFavoritesServerList(AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse)
		{
			return _RequestFavoritesServerList(Self, iApp, ref ppchFilters, nFilters, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestHistoryServerList")]
		private static extern HServerListRequest _RequestHistoryServerList(IntPtr self, AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestHistoryServerList(IntPtr self, AppId iApp, ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestHistoryServerList(AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse)
		{
			return _RequestHistoryServerList(Self, iApp, ref ppchFilters, nFilters, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RequestSpectatorServerList")]
		private static extern HServerListRequest _RequestSpectatorServerList(IntPtr self, AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse);
#else
		private static HServerListRequest _RequestSpectatorServerList(IntPtr self, AppId iApp, ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerListRequest RequestSpectatorServerList(AppId iApp, [In][Out] ref MatchMakingKeyValuePair[] ppchFilters, uint nFilters, IntPtr pRequestServersResponse)
		{
			return _RequestSpectatorServerList(Self, iApp, ref ppchFilters, nFilters, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_ReleaseRequest")]
		private static extern void _ReleaseRequest(IntPtr self, HServerListRequest hServerListRequest);
#else
		private static void _ReleaseRequest(IntPtr self, HServerListRequest hServerListRequest) { }
#endif

		internal void ReleaseRequest(HServerListRequest hServerListRequest)
		{
			_ReleaseRequest(Self, hServerListRequest);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_GetServerDetails")]
		private static extern IntPtr _GetServerDetails(IntPtr self, HServerListRequest hRequest, int iServer);
#else
		private static IntPtr _GetServerDetails(IntPtr self, HServerListRequest hRequest, int iServer) => default;
#endif

		internal gameserveritem_t GetServerDetails(HServerListRequest hRequest, int iServer)
		{
			return _GetServerDetails(Self, hRequest, iServer).ToType<gameserveritem_t>();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_CancelQuery")]
		private static extern void _CancelQuery(IntPtr self, HServerListRequest hRequest);
#else
		private static void _CancelQuery(IntPtr self, HServerListRequest hRequest) { }
#endif

		internal void CancelQuery(HServerListRequest hRequest)
		{
			_CancelQuery(Self, hRequest);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RefreshQuery")]
		private static extern void _RefreshQuery(IntPtr self, HServerListRequest hRequest);
#else
		private static void _RefreshQuery(IntPtr self, HServerListRequest hRequest) { }
#endif

		internal void RefreshQuery(HServerListRequest hRequest)
		{
			_RefreshQuery(Self, hRequest);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_IsRefreshing")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsRefreshing(IntPtr self, HServerListRequest hRequest);
#else
		private static bool _IsRefreshing(IntPtr self, HServerListRequest hRequest) => default;
#endif

		internal bool IsRefreshing(HServerListRequest hRequest)
		{
			return _IsRefreshing(Self, hRequest);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_GetServerCount")]
		private static extern int _GetServerCount(IntPtr self, HServerListRequest hRequest);
#else
		private static int _GetServerCount(IntPtr self, HServerListRequest hRequest) => default;
#endif

		internal int GetServerCount(HServerListRequest hRequest)
		{
			return _GetServerCount(Self, hRequest);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_RefreshServer")]
		private static extern void _RefreshServer(IntPtr self, HServerListRequest hRequest, int iServer);
#else
		private static void _RefreshServer(IntPtr self, HServerListRequest hRequest, int iServer) { }
#endif

		internal void RefreshServer(HServerListRequest hRequest, int iServer)
		{
			_RefreshServer(Self, hRequest, iServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_PingServer")]
		private static extern HServerQuery _PingServer(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse);
#else
		private static HServerQuery _PingServer(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerQuery PingServer(uint unIP, ushort usPort, IntPtr pRequestServersResponse)
		{
			return _PingServer(Self, unIP, usPort, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_PlayerDetails")]
		private static extern HServerQuery _PlayerDetails(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse);
#else
		private static HServerQuery _PlayerDetails(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerQuery PlayerDetails(uint unIP, ushort usPort, IntPtr pRequestServersResponse)
		{
			return _PlayerDetails(Self, unIP, usPort, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_ServerRules")]
		private static extern HServerQuery _ServerRules(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse);
#else
		private static HServerQuery _ServerRules(IntPtr self, uint unIP, ushort usPort, IntPtr pRequestServersResponse) => default;
#endif

		internal HServerQuery ServerRules(uint unIP, ushort usPort, IntPtr pRequestServersResponse)
		{
			return _ServerRules(Self, unIP, usPort, pRequestServersResponse);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMatchmakingServers_CancelServerQuery")]
		private static extern void _CancelServerQuery(IntPtr self, HServerQuery hServerQuery);
#else
		private static void _CancelServerQuery(IntPtr self, HServerQuery hServerQuery) { }
#endif

		internal void CancelServerQuery(HServerQuery hServerQuery)
		{
			_CancelServerQuery(Self, hServerQuery);
		}
	}
}

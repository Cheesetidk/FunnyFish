using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamNetworkingSockets : SteamInterface
	{
		internal ISteamNetworkingSockets(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamNetworkingSockets_SteamAPI_v012();
#else
		internal static IntPtr SteamAPI_SteamNetworkingSockets_SteamAPI_v012() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamNetworkingSockets_SteamAPI_v012();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012();
#else
		internal static IntPtr SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012() => default;
#endif

		public override IntPtr GetServerInterfacePointer()
		{
			return SteamAPI_SteamGameServerNetworkingSockets_SteamAPI_v012();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateListenSocketIP")]
		private static extern Socket _CreateListenSocketIP(IntPtr self, ref NetAddress localAddress, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Socket _CreateListenSocketIP(IntPtr self, ref NetAddress localAddress, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Socket CreateListenSocketIP(ref NetAddress localAddress, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _CreateListenSocketIP(Self, ref localAddress, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ConnectByIPAddress")]
		private static extern Connection _ConnectByIPAddress(IntPtr self, ref NetAddress address, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Connection _ConnectByIPAddress(IntPtr self, ref NetAddress address, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Connection ConnectByIPAddress(ref NetAddress address, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _ConnectByIPAddress(Self, ref address, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2P")]
		private static extern Socket _CreateListenSocketP2P(IntPtr self, int nLocalVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Socket _CreateListenSocketP2P(IntPtr self, int nLocalVirtualPort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Socket CreateListenSocketP2P(int nLocalVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _CreateListenSocketP2P(Self, nLocalVirtualPort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ConnectP2P")]
		private static extern Connection _ConnectP2P(IntPtr self, ref NetIdentity identityRemote, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Connection _ConnectP2P(IntPtr self, ref NetIdentity identityRemote, int nRemoteVirtualPort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Connection ConnectP2P(ref NetIdentity identityRemote, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _ConnectP2P(Self, ref identityRemote, nRemoteVirtualPort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_AcceptConnection")]
		private static extern Result _AcceptConnection(IntPtr self, Connection hConn);
#else
		private static Result _AcceptConnection(IntPtr self, Connection hConn) => default;
#endif

		internal Result AcceptConnection(Connection hConn)
		{
			return _AcceptConnection(Self, hConn);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CloseConnection")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CloseConnection(IntPtr self, Connection hPeer, int nReason, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszDebug, [MarshalAs(UnmanagedType.U1)] bool bEnableLinger);
#else
		private static bool _CloseConnection(IntPtr self, Connection hPeer, int nReason, string pszDebug, bool bEnableLinger) => default;
#endif

		internal bool CloseConnection(Connection hPeer, int nReason, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszDebug, [MarshalAs(UnmanagedType.U1)] bool bEnableLinger)
		{
			return _CloseConnection(Self, hPeer, nReason, pszDebug, bEnableLinger);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CloseListenSocket")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CloseListenSocket(IntPtr self, Socket hSocket);
#else
		private static bool _CloseListenSocket(IntPtr self, Socket hSocket) => default;
#endif

		internal bool CloseListenSocket(Socket hSocket)
		{
			return _CloseListenSocket(Self, hSocket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SetConnectionUserData")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConnectionUserData(IntPtr self, Connection hPeer, long nUserData);
#else
		private static bool _SetConnectionUserData(IntPtr self, Connection hPeer, long nUserData) => default;
#endif

		internal bool SetConnectionUserData(Connection hPeer, long nUserData)
		{
			return _SetConnectionUserData(Self, hPeer, nUserData);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetConnectionUserData")]
		private static extern long _GetConnectionUserData(IntPtr self, Connection hPeer);
#else
		private static long _GetConnectionUserData(IntPtr self, Connection hPeer) => default;
#endif

		internal long GetConnectionUserData(Connection hPeer)
		{
			return _GetConnectionUserData(Self, hPeer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SetConnectionName")]
		private static extern void _SetConnectionName(IntPtr self, Connection hPeer, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszName);
#else
		private static void _SetConnectionName(IntPtr self, Connection hPeer, string pszName) { }
#endif

		internal void SetConnectionName(Connection hPeer, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszName)
		{
			_SetConnectionName(Self, hPeer, pszName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetConnectionName")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetConnectionName(IntPtr self, Connection hPeer, IntPtr pszName, int nMaxLen);
#else
		private static bool _GetConnectionName(IntPtr self, Connection hPeer, IntPtr pszName, int nMaxLen) => default;
#endif

		internal bool GetConnectionName(Connection hPeer, out string pszName)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			bool result = _GetConnectionName(Self, hPeer, m, 32768);
			pszName = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SendMessageToConnection")]
		private static extern Result _SendMessageToConnection(IntPtr self, Connection hConn, IntPtr pData, uint cbData, int nSendFlags, ref long pOutMessageNumber);
#else
		private static Result _SendMessageToConnection(IntPtr self, Connection hConn, IntPtr pData, uint cbData, int nSendFlags, ref long pOutMessageNumber) => default;
#endif

		internal Result SendMessageToConnection(Connection hConn, IntPtr pData, uint cbData, int nSendFlags, ref long pOutMessageNumber)
		{
			return _SendMessageToConnection(Self, hConn, pData, cbData, nSendFlags, ref pOutMessageNumber);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SendMessages")]
		private unsafe static extern void _SendMessages(IntPtr self, int nMessages, NetMsg** pMessages, long* pOutMessageNumberOrResult);
#else
		private unsafe static void _SendMessages(IntPtr self, int nMessages, NetMsg** pMessages, long* pOutMessageNumberOrResult) { }
#endif

		internal unsafe void SendMessages(int nMessages, NetMsg** pMessages, long* pOutMessageNumberOrResult)
		{
			_SendMessages(Self, nMessages, pMessages, pOutMessageNumberOrResult);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_FlushMessagesOnConnection")]
		private static extern Result _FlushMessagesOnConnection(IntPtr self, Connection hConn);
#else
		private static Result _FlushMessagesOnConnection(IntPtr self, Connection hConn) => default;
#endif

		internal Result FlushMessagesOnConnection(Connection hConn)
		{
			return _FlushMessagesOnConnection(Self, hConn);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnConnection")]
		private static extern int _ReceiveMessagesOnConnection(IntPtr self, Connection hConn, IntPtr ppOutMessages, int nMaxMessages);
#else
		private static int _ReceiveMessagesOnConnection(IntPtr self, Connection hConn, IntPtr ppOutMessages, int nMaxMessages) => default;
#endif

		internal int ReceiveMessagesOnConnection(Connection hConn, IntPtr ppOutMessages, int nMaxMessages)
		{
			return _ReceiveMessagesOnConnection(Self, hConn, ppOutMessages, nMaxMessages);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetConnectionInfo")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetConnectionInfo(IntPtr self, Connection hConn, ref ConnectionInfo pInfo);
#else
		private static bool _GetConnectionInfo(IntPtr self, Connection hConn, ref ConnectionInfo pInfo) => default;
#endif

		internal bool GetConnectionInfo(Connection hConn, ref ConnectionInfo pInfo)
		{
			return _GetConnectionInfo(Self, hConn, ref pInfo);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetConnectionRealTimeStatus")]
		private static extern Result _GetConnectionRealTimeStatus(IntPtr self, Connection hConn, ref ConnectionStatus pStatus, int nLanes, [In][Out] ConnectionLaneStatus[] pLanes);
#else
		private static Result _GetConnectionRealTimeStatus(IntPtr self, Connection hConn, ref ConnectionStatus pStatus, int nLanes, ConnectionLaneStatus[] pLanes) => default;
#endif

		internal Result GetConnectionRealTimeStatus(Connection hConn, ref ConnectionStatus pStatus, int nLanes, [In][Out] ConnectionLaneStatus[] pLanes)
		{
			return _GetConnectionRealTimeStatus(Self, hConn, ref pStatus, nLanes, pLanes);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetDetailedConnectionStatus")]
		private static extern int _GetDetailedConnectionStatus(IntPtr self, Connection hConn, IntPtr pszBuf, int cbBuf);
#else
		private static int _GetDetailedConnectionStatus(IntPtr self, Connection hConn, IntPtr pszBuf, int cbBuf) => default;
#endif

		internal int GetDetailedConnectionStatus(Connection hConn, out string pszBuf)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			int result = _GetDetailedConnectionStatus(Self, hConn, m, 32768);
			pszBuf = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetListenSocketAddress")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetListenSocketAddress(IntPtr self, Socket hSocket, ref NetAddress address);
#else
		private static bool _GetListenSocketAddress(IntPtr self, Socket hSocket, ref NetAddress address) => default;
#endif

		internal bool GetListenSocketAddress(Socket hSocket, ref NetAddress address)
		{
			return _GetListenSocketAddress(Self, hSocket, ref address);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateSocketPair")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CreateSocketPair(IntPtr self, [In][Out] Connection[] pOutConnection1, [In][Out] Connection[] pOutConnection2, [MarshalAs(UnmanagedType.U1)] bool bUseNetworkLoopback, ref NetIdentity pIdentity1, ref NetIdentity pIdentity2);
#else
		private static bool _CreateSocketPair(IntPtr self, Connection[] pOutConnection1, Connection[] pOutConnection2, bool bUseNetworkLoopback, ref NetIdentity pIdentity1, ref NetIdentity pIdentity2) => default;
#endif

		internal bool CreateSocketPair([In][Out] Connection[] pOutConnection1, [In][Out] Connection[] pOutConnection2, [MarshalAs(UnmanagedType.U1)] bool bUseNetworkLoopback, ref NetIdentity pIdentity1, ref NetIdentity pIdentity2)
		{
			return _CreateSocketPair(Self, pOutConnection1, pOutConnection2, bUseNetworkLoopback, ref pIdentity1, ref pIdentity2);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ConfigureConnectionLanes")]
		private static extern Result _ConfigureConnectionLanes(IntPtr self, Connection hConn, int nNumLanes, [In][Out] int[] pLanePriorities, [In][Out] ushort[] pLaneWeights);
#else
		private static Result _ConfigureConnectionLanes(IntPtr self, Connection hConn, int nNumLanes, int[] pLanePriorities, ushort[] pLaneWeights) => default;
#endif

		internal Result ConfigureConnectionLanes(Connection hConn, int nNumLanes, [In][Out] int[] pLanePriorities, [In][Out] ushort[] pLaneWeights)
		{
			return _ConfigureConnectionLanes(Self, hConn, nNumLanes, pLanePriorities, pLaneWeights);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetIdentity")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetIdentity(IntPtr self, ref NetIdentity pIdentity);
#else
		private static bool _GetIdentity(IntPtr self, ref NetIdentity pIdentity) => default;
#endif

		internal bool GetIdentity(ref NetIdentity pIdentity)
		{
			return _GetIdentity(Self, ref pIdentity);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_InitAuthentication")]
		private static extern SteamNetworkingAvailability _InitAuthentication(IntPtr self);
#else
		private static SteamNetworkingAvailability _InitAuthentication(IntPtr self) => default;
#endif

		internal SteamNetworkingAvailability InitAuthentication()
		{
			return _InitAuthentication(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetAuthenticationStatus")]
		private static extern SteamNetworkingAvailability _GetAuthenticationStatus(IntPtr self, ref SteamNetAuthenticationStatus_t pDetails);
#else
		private static SteamNetworkingAvailability _GetAuthenticationStatus(IntPtr self, ref SteamNetAuthenticationStatus_t pDetails) => default;
#endif

		internal SteamNetworkingAvailability GetAuthenticationStatus(ref SteamNetAuthenticationStatus_t pDetails)
		{
			return _GetAuthenticationStatus(Self, ref pDetails);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreatePollGroup")]
		private static extern HSteamNetPollGroup _CreatePollGroup(IntPtr self);
#else
		private static HSteamNetPollGroup _CreatePollGroup(IntPtr self) => default;
#endif

		internal HSteamNetPollGroup CreatePollGroup()
		{
			return _CreatePollGroup(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_DestroyPollGroup")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _DestroyPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup);
#else
		private static bool _DestroyPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup) => default;
#endif

		internal bool DestroyPollGroup(HSteamNetPollGroup hPollGroup)
		{
			return _DestroyPollGroup(Self, hPollGroup);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SetConnectionPollGroup")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConnectionPollGroup(IntPtr self, Connection hConn, HSteamNetPollGroup hPollGroup);
#else
		private static bool _SetConnectionPollGroup(IntPtr self, Connection hConn, HSteamNetPollGroup hPollGroup) => default;
#endif

		internal bool SetConnectionPollGroup(Connection hConn, HSteamNetPollGroup hPollGroup)
		{
			return _SetConnectionPollGroup(Self, hConn, hPollGroup);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ReceiveMessagesOnPollGroup")]
		private static extern int _ReceiveMessagesOnPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup, IntPtr ppOutMessages, int nMaxMessages);
#else
		private static int _ReceiveMessagesOnPollGroup(IntPtr self, HSteamNetPollGroup hPollGroup, IntPtr ppOutMessages, int nMaxMessages) => default;
#endif

		internal int ReceiveMessagesOnPollGroup(HSteamNetPollGroup hPollGroup, IntPtr ppOutMessages, int nMaxMessages)
		{
			return _ReceiveMessagesOnPollGroup(Self, hPollGroup, ppOutMessages, nMaxMessages);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ReceivedRelayAuthTicket")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ReceivedRelayAuthTicket(IntPtr self, IntPtr pvTicket, int cbTicket, [In][Out] SteamDatagramRelayAuthTicket[] pOutParsedTicket);
#else
		private static bool _ReceivedRelayAuthTicket(IntPtr self, IntPtr pvTicket, int cbTicket, SteamDatagramRelayAuthTicket[] pOutParsedTicket) => default;
#endif

		internal bool ReceivedRelayAuthTicket(IntPtr pvTicket, int cbTicket, [In][Out] SteamDatagramRelayAuthTicket[] pOutParsedTicket)
		{
			return _ReceivedRelayAuthTicket(Self, pvTicket, cbTicket, pOutParsedTicket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_FindRelayAuthTicketForServer")]
		private static extern int _FindRelayAuthTicketForServer(IntPtr self, ref NetIdentity identityGameServer, int nRemoteVirtualPort, [In][Out] SteamDatagramRelayAuthTicket[] pOutParsedTicket);
#else
		private static int _FindRelayAuthTicketForServer(IntPtr self, ref NetIdentity identityGameServer, int nRemoteVirtualPort, SteamDatagramRelayAuthTicket[] pOutParsedTicket) => default;
#endif

		internal int FindRelayAuthTicketForServer(ref NetIdentity identityGameServer, int nRemoteVirtualPort, [In][Out] SteamDatagramRelayAuthTicket[] pOutParsedTicket)
		{
			return _FindRelayAuthTicketForServer(Self, ref identityGameServer, nRemoteVirtualPort, pOutParsedTicket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ConnectToHostedDedicatedServer")]
		private static extern Connection _ConnectToHostedDedicatedServer(IntPtr self, ref NetIdentity identityTarget, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Connection _ConnectToHostedDedicatedServer(IntPtr self, ref NetIdentity identityTarget, int nRemoteVirtualPort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Connection ConnectToHostedDedicatedServer(ref NetIdentity identityTarget, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _ConnectToHostedDedicatedServer(Self, ref identityTarget, nRemoteVirtualPort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPort")]
		private static extern ushort _GetHostedDedicatedServerPort(IntPtr self);
#else
		private static ushort _GetHostedDedicatedServerPort(IntPtr self) => default;
#endif

		internal ushort GetHostedDedicatedServerPort()
		{
			return _GetHostedDedicatedServerPort(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerPOPID")]
		private static extern SteamNetworkingPOPID _GetHostedDedicatedServerPOPID(IntPtr self);
#else
		private static SteamNetworkingPOPID _GetHostedDedicatedServerPOPID(IntPtr self) => default;
#endif

		internal SteamNetworkingPOPID GetHostedDedicatedServerPOPID()
		{
			return _GetHostedDedicatedServerPOPID(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetHostedDedicatedServerAddress")]
		private static extern Result _GetHostedDedicatedServerAddress(IntPtr self, ref SteamDatagramHostedAddress pRouting);
#else
		private static Result _GetHostedDedicatedServerAddress(IntPtr self, ref SteamDatagramHostedAddress pRouting) => default;
#endif

		internal Result GetHostedDedicatedServerAddress(ref SteamDatagramHostedAddress pRouting)
		{
			return _GetHostedDedicatedServerAddress(Self, ref pRouting);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateHostedDedicatedServerListenSocket")]
		private static extern Socket _CreateHostedDedicatedServerListenSocket(IntPtr self, int nLocalVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Socket _CreateHostedDedicatedServerListenSocket(IntPtr self, int nLocalVirtualPort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Socket CreateHostedDedicatedServerListenSocket(int nLocalVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _CreateHostedDedicatedServerListenSocket(Self, nLocalVirtualPort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetGameCoordinatorServerLogin")]
		private static extern Result _GetGameCoordinatorServerLogin(IntPtr self, ref SteamDatagramGameCoordinatorServerLogin pLoginInfo, ref int pcbSignedBlob, IntPtr pBlob);
#else
		private static Result _GetGameCoordinatorServerLogin(IntPtr self, ref SteamDatagramGameCoordinatorServerLogin pLoginInfo, ref int pcbSignedBlob, IntPtr pBlob) => default;
#endif

		internal Result GetGameCoordinatorServerLogin(ref SteamDatagramGameCoordinatorServerLogin pLoginInfo, ref int pcbSignedBlob, IntPtr pBlob)
		{
			return _GetGameCoordinatorServerLogin(Self, ref pLoginInfo, ref pcbSignedBlob, pBlob);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ConnectP2PCustomSignaling")]
		private static extern Connection _ConnectP2PCustomSignaling(IntPtr self, IntPtr pSignaling, ref NetIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Connection _ConnectP2PCustomSignaling(IntPtr self, IntPtr pSignaling, ref NetIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Connection ConnectP2PCustomSignaling(IntPtr pSignaling, ref NetIdentity pPeerIdentity, int nRemoteVirtualPort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _ConnectP2PCustomSignaling(Self, pSignaling, ref pPeerIdentity, nRemoteVirtualPort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ReceivedP2PCustomSignal")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ReceivedP2PCustomSignal(IntPtr self, IntPtr pMsg, int cbMsg, IntPtr pContext);
#else
		private static bool _ReceivedP2PCustomSignal(IntPtr self, IntPtr pMsg, int cbMsg, IntPtr pContext) => default;
#endif

		internal bool ReceivedP2PCustomSignal(IntPtr pMsg, int cbMsg, IntPtr pContext)
		{
			return _ReceivedP2PCustomSignal(Self, pMsg, cbMsg, pContext);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetCertificateRequest")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetCertificateRequest(IntPtr self, ref int pcbBlob, IntPtr pBlob, ref NetErrorMessage errMsg);
#else
		private static bool _GetCertificateRequest(IntPtr self, ref int pcbBlob, IntPtr pBlob, ref NetErrorMessage errMsg) => default;
#endif

		internal bool GetCertificateRequest(ref int pcbBlob, IntPtr pBlob, ref NetErrorMessage errMsg)
		{
			return _GetCertificateRequest(Self, ref pcbBlob, pBlob, ref errMsg);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_SetCertificate")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetCertificate(IntPtr self, IntPtr pCertificate, int cbCertificate, ref NetErrorMessage errMsg);
#else
		private static bool _SetCertificate(IntPtr self, IntPtr pCertificate, int cbCertificate, ref NetErrorMessage errMsg) => default;
#endif

		internal bool SetCertificate(IntPtr pCertificate, int cbCertificate, ref NetErrorMessage errMsg)
		{
			return _SetCertificate(Self, pCertificate, cbCertificate, ref errMsg);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_ResetIdentity")]
		private static extern void _ResetIdentity(IntPtr self, ref NetIdentity pIdentity);
#else
		private static void _ResetIdentity(IntPtr self, ref NetIdentity pIdentity) { }
#endif

		internal void ResetIdentity(ref NetIdentity pIdentity)
		{
			_ResetIdentity(Self, ref pIdentity);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_RunCallbacks")]
		private static extern void _RunCallbacks(IntPtr self);
#else
		private static void _RunCallbacks(IntPtr self) { }
#endif

		internal void RunCallbacks()
		{
			_RunCallbacks(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_BeginAsyncRequestFakeIP")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BeginAsyncRequestFakeIP(IntPtr self, int nNumPorts);
#else
		private static bool _BeginAsyncRequestFakeIP(IntPtr self, int nNumPorts) => default;
#endif

		internal bool BeginAsyncRequestFakeIP(int nNumPorts)
		{
			return _BeginAsyncRequestFakeIP(Self, nNumPorts);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetFakeIP")]
		private static extern void _GetFakeIP(IntPtr self, int idxFirstPort, ref SteamNetworkingFakeIPResult_t pInfo);
#else
		private static void _GetFakeIP(IntPtr self, int idxFirstPort, ref SteamNetworkingFakeIPResult_t pInfo) { }
#endif

		internal void GetFakeIP(int idxFirstPort, ref SteamNetworkingFakeIPResult_t pInfo)
		{
			_GetFakeIP(Self, idxFirstPort, ref pInfo);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateListenSocketP2PFakeIP")]
		private static extern Socket _CreateListenSocketP2PFakeIP(IntPtr self, int idxFakePort, int nOptions, [In][Out] NetKeyValue[] pOptions);
#else
		private static Socket _CreateListenSocketP2PFakeIP(IntPtr self, int idxFakePort, int nOptions, NetKeyValue[] pOptions) => default;
#endif

		internal Socket CreateListenSocketP2PFakeIP(int idxFakePort, int nOptions, [In][Out] NetKeyValue[] pOptions)
		{
			return _CreateListenSocketP2PFakeIP(Self, idxFakePort, nOptions, pOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_GetRemoteFakeIPForConnection")]
		private static extern Result _GetRemoteFakeIPForConnection(IntPtr self, Connection hConn, [In][Out] NetAddress[] pOutAddr);
#else
		private static Result _GetRemoteFakeIPForConnection(IntPtr self, Connection hConn, NetAddress[] pOutAddr) => default;
#endif

		internal Result GetRemoteFakeIPForConnection(Connection hConn, [In][Out] NetAddress[] pOutAddr)
		{
			return _GetRemoteFakeIPForConnection(Self, hConn, pOutAddr);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingSockets_CreateFakeUDPPort")]
		private static extern IntPtr _CreateFakeUDPPort(IntPtr self, int idxFakeServerPort);
#else
		private static IntPtr _CreateFakeUDPPort(IntPtr self, int idxFakeServerPort) => default;
#endif

		internal IntPtr CreateFakeUDPPort(int idxFakeServerPort)
		{
			return _CreateFakeUDPPort(Self, idxFakeServerPort);
		}
	}
}

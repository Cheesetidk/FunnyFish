using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamGameServer : SteamInterface
	{
		internal ISteamGameServer(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamGameServer_v015();
#else
		internal static IntPtr SteamAPI_SteamGameServer_v015() => default;
#endif

		public override IntPtr GetServerInterfacePointer()
		{
			return SteamAPI_SteamGameServer_v015();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetProduct")]
		private static extern void _SetProduct(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszProduct);
#else
		private static void _SetProduct(IntPtr self, string pszProduct) { }
#endif

		internal void SetProduct([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszProduct)
		{
			_SetProduct(Self, pszProduct);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetGameDescription")]
		private static extern void _SetGameDescription(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszGameDescription);
#else
		private static void _SetGameDescription(IntPtr self, string pszGameDescription) { }
#endif

		internal void SetGameDescription([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszGameDescription)
		{
			_SetGameDescription(Self, pszGameDescription);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetModDir")]
		private static extern void _SetModDir(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszModDir);
#else
		private static void _SetModDir(IntPtr self, string pszModDir) { }
#endif

		internal void SetModDir([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszModDir)
		{
			_SetModDir(Self, pszModDir);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetDedicatedServer")]
		private static extern void _SetDedicatedServer(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bDedicated);
#else
		private static void _SetDedicatedServer(IntPtr self, bool bDedicated) { }
#endif

		internal void SetDedicatedServer([MarshalAs(UnmanagedType.U1)] bool bDedicated)
		{
			_SetDedicatedServer(Self, bDedicated);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_LogOn")]
		private static extern void _LogOn(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszToken);
#else
		private static void _LogOn(IntPtr self, string pszToken) { }
#endif

		internal void LogOn([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszToken)
		{
			_LogOn(Self, pszToken);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_LogOnAnonymous")]
		private static extern void _LogOnAnonymous(IntPtr self);
#else
		private static void _LogOnAnonymous(IntPtr self) { }
#endif

		internal void LogOnAnonymous()
		{
			_LogOnAnonymous(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_LogOff")]
		private static extern void _LogOff(IntPtr self);
#else
		private static void _LogOff(IntPtr self) { }
#endif

		internal void LogOff()
		{
			_LogOff(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_BLoggedOn")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BLoggedOn(IntPtr self);
#else
		private static bool _BLoggedOn(IntPtr self) => default;
#endif

		internal bool BLoggedOn()
		{
			return _BLoggedOn(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_BSecure")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BSecure(IntPtr self);
#else
		private static bool _BSecure(IntPtr self) => default;
#endif

		internal bool BSecure()
		{
			return _BSecure(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetSteamID")]
		private static extern SteamId _GetSteamID(IntPtr self);
#else
		private static SteamId _GetSteamID(IntPtr self) => default;
#endif

		internal SteamId GetSteamID()
		{
			return _GetSteamID(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_WasRestartRequested")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _WasRestartRequested(IntPtr self);
#else
		private static bool _WasRestartRequested(IntPtr self) => default;
#endif

		internal bool WasRestartRequested()
		{
			return _WasRestartRequested(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetMaxPlayerCount")]
		private static extern void _SetMaxPlayerCount(IntPtr self, int cPlayersMax);
#else
		private static void _SetMaxPlayerCount(IntPtr self, int cPlayersMax) { }
#endif

		internal void SetMaxPlayerCount(int cPlayersMax)
		{
			_SetMaxPlayerCount(Self, cPlayersMax);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetBotPlayerCount")]
		private static extern void _SetBotPlayerCount(IntPtr self, int cBotplayers);
#else
		private static void _SetBotPlayerCount(IntPtr self, int cBotplayers) { }
#endif

		internal void SetBotPlayerCount(int cBotplayers)
		{
			_SetBotPlayerCount(Self, cBotplayers);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetServerName")]
		private static extern void _SetServerName(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszServerName);
#else
		private static void _SetServerName(IntPtr self, string pszServerName) { }
#endif

		internal void SetServerName([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszServerName)
		{
			_SetServerName(Self, pszServerName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetMapName")]
		private static extern void _SetMapName(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszMapName);
#else
		private static void _SetMapName(IntPtr self, string pszMapName) { }
#endif

		internal void SetMapName([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszMapName)
		{
			_SetMapName(Self, pszMapName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetPasswordProtected")]
		private static extern void _SetPasswordProtected(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bPasswordProtected);
#else
		private static void _SetPasswordProtected(IntPtr self, bool bPasswordProtected) { }
#endif

		internal void SetPasswordProtected([MarshalAs(UnmanagedType.U1)] bool bPasswordProtected)
		{
			_SetPasswordProtected(Self, bPasswordProtected);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetSpectatorPort")]
		private static extern void _SetSpectatorPort(IntPtr self, ushort unSpectatorPort);
#else
		private static void _SetSpectatorPort(IntPtr self, ushort unSpectatorPort) { }
#endif

		internal void SetSpectatorPort(ushort unSpectatorPort)
		{
			_SetSpectatorPort(Self, unSpectatorPort);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetSpectatorServerName")]
		private static extern void _SetSpectatorServerName(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszSpectatorServerName);
#else
		private static void _SetSpectatorServerName(IntPtr self, string pszSpectatorServerName) { }
#endif

		internal void SetSpectatorServerName([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszSpectatorServerName)
		{
			_SetSpectatorServerName(Self, pszSpectatorServerName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_ClearAllKeyValues")]
		private static extern void _ClearAllKeyValues(IntPtr self);
#else
		private static void _ClearAllKeyValues(IntPtr self) { }
#endif

		internal void ClearAllKeyValues()
		{
			_ClearAllKeyValues(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetKeyValue")]
		private static extern void _SetKeyValue(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pKey, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pValue);
#else
		private static void _SetKeyValue(IntPtr self, string pKey, string pValue) { }
#endif

		internal void SetKeyValue([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pKey, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pValue)
		{
			_SetKeyValue(Self, pKey, pValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetGameTags")]
		private static extern void _SetGameTags(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchGameTags);
#else
		private static void _SetGameTags(IntPtr self, string pchGameTags) { }
#endif

		internal void SetGameTags([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchGameTags)
		{
			_SetGameTags(Self, pchGameTags);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetGameData")]
		private static extern void _SetGameData(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchGameData);
#else
		private static void _SetGameData(IntPtr self, string pchGameData) { }
#endif

		internal void SetGameData([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchGameData)
		{
			_SetGameData(Self, pchGameData);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetRegion")]
		private static extern void _SetRegion(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszRegion);
#else
		private static void _SetRegion(IntPtr self, string pszRegion) { }
#endif

		internal void SetRegion([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszRegion)
		{
			_SetRegion(Self, pszRegion);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SetAdvertiseServerActive")]
		private static extern void _SetAdvertiseServerActive(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bActive);
#else
		private static void _SetAdvertiseServerActive(IntPtr self, bool bActive) { }
#endif

		internal void SetAdvertiseServerActive([MarshalAs(UnmanagedType.U1)] bool bActive)
		{
			_SetAdvertiseServerActive(Self, bActive);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetAuthSessionTicket")]
		private static extern HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSnid);
#else
		private static HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSnid) => default;
#endif

		internal HAuthTicket GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSnid)
		{
			return _GetAuthSessionTicket(Self, pTicket, cbMaxTicket, ref pcbTicket, ref pSnid);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_BeginAuthSession")]
		private static extern BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID);
#else
		private static BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) => default;
#endif

		internal BeginAuthResult BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID)
		{
			return _BeginAuthSession(Self, pAuthTicket, cbAuthTicket, steamID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_EndAuthSession")]
		private static extern void _EndAuthSession(IntPtr self, SteamId steamID);
#else
		private static void _EndAuthSession(IntPtr self, SteamId steamID) { }
#endif

		internal void EndAuthSession(SteamId steamID)
		{
			_EndAuthSession(Self, steamID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_CancelAuthTicket")]
		private static extern void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket);
#else
		private static void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket) { }
#endif

		internal void CancelAuthTicket(HAuthTicket hAuthTicket)
		{
			_CancelAuthTicket(Self, hAuthTicket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_UserHasLicenseForApp")]
		private static extern UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID);
#else
		private static UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID) => default;
#endif

		internal UserHasLicenseForAppResult UserHasLicenseForApp(SteamId steamID, AppId appID)
		{
			return _UserHasLicenseForApp(Self, steamID, appID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_RequestUserGroupStatus")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _RequestUserGroupStatus(IntPtr self, SteamId steamIDUser, SteamId steamIDGroup);
#else
		private static bool _RequestUserGroupStatus(IntPtr self, SteamId steamIDUser, SteamId steamIDGroup) => default;
#endif

		internal bool RequestUserGroupStatus(SteamId steamIDUser, SteamId steamIDGroup)
		{
			return _RequestUserGroupStatus(Self, steamIDUser, steamIDGroup);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetGameplayStats")]
		private static extern void _GetGameplayStats(IntPtr self);
#else
		private static void _GetGameplayStats(IntPtr self) { }
#endif

		internal void GetGameplayStats()
		{
			_GetGameplayStats(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetServerReputation")]
		private static extern SteamAPICall_t _GetServerReputation(IntPtr self);
#else
		private static SteamAPICall_t _GetServerReputation(IntPtr self) => default;
#endif

		internal CallResult<GSReputation_t> GetServerReputation()
		{
			return new CallResult<GSReputation_t>(_GetServerReputation(Self), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetPublicIP")]
		private static extern SteamIPAddress _GetPublicIP(IntPtr self);
#else
		private static SteamIPAddress _GetPublicIP(IntPtr self) => default;
#endif

		internal SteamIPAddress GetPublicIP()
		{
			return _GetPublicIP(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_HandleIncomingPacket")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _HandleIncomingPacket(IntPtr self, IntPtr pData, int cbData, uint srcIP, ushort srcPort);
#else
		private static bool _HandleIncomingPacket(IntPtr self, IntPtr pData, int cbData, uint srcIP, ushort srcPort) => default;
#endif

		internal bool HandleIncomingPacket(IntPtr pData, int cbData, uint srcIP, ushort srcPort)
		{
			return _HandleIncomingPacket(Self, pData, cbData, srcIP, srcPort);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_GetNextOutgoingPacket")]
		private static extern int _GetNextOutgoingPacket(IntPtr self, IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref ushort pPort);
#else
		private static int _GetNextOutgoingPacket(IntPtr self, IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref ushort pPort) => default;
#endif

		internal int GetNextOutgoingPacket(IntPtr pOut, int cbMaxOut, ref uint pNetAdr, ref ushort pPort)
		{
			return _GetNextOutgoingPacket(Self, pOut, cbMaxOut, ref pNetAdr, ref pPort);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_AssociateWithClan")]
		private static extern SteamAPICall_t _AssociateWithClan(IntPtr self, SteamId steamIDClan);
#else
		private static SteamAPICall_t _AssociateWithClan(IntPtr self, SteamId steamIDClan) => default;
#endif

		internal CallResult<AssociateWithClanResult_t> AssociateWithClan(SteamId steamIDClan)
		{
			return new CallResult<AssociateWithClanResult_t>(_AssociateWithClan(Self, steamIDClan), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_ComputeNewPlayerCompatibility")]
		private static extern SteamAPICall_t _ComputeNewPlayerCompatibility(IntPtr self, SteamId steamIDNewPlayer);
#else
		private static SteamAPICall_t _ComputeNewPlayerCompatibility(IntPtr self, SteamId steamIDNewPlayer) => default;
#endif

		internal CallResult<ComputeNewPlayerCompatibilityResult_t> ComputeNewPlayerCompatibility(SteamId steamIDNewPlayer)
		{
			return new CallResult<ComputeNewPlayerCompatibilityResult_t>(_ComputeNewPlayerCompatibility(Self, steamIDNewPlayer), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SendUserConnectAndAuthenticate_DEPRECATED")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SendUserConnectAndAuthenticate_DEPRECATED(IntPtr self, uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref SteamId pSteamIDUser);
#else
		private static bool _SendUserConnectAndAuthenticate_DEPRECATED(IntPtr self, uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref SteamId pSteamIDUser) => default;
#endif

		internal bool SendUserConnectAndAuthenticate_DEPRECATED(uint unIPClient, IntPtr pvAuthBlob, uint cubAuthBlobSize, ref SteamId pSteamIDUser)
		{
			return _SendUserConnectAndAuthenticate_DEPRECATED(Self, unIPClient, pvAuthBlob, cubAuthBlobSize, ref pSteamIDUser);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_CreateUnauthenticatedUserConnection")]
		private static extern SteamId _CreateUnauthenticatedUserConnection(IntPtr self);
#else
		private static SteamId _CreateUnauthenticatedUserConnection(IntPtr self) => default;
#endif

		internal SteamId CreateUnauthenticatedUserConnection()
		{
			return _CreateUnauthenticatedUserConnection(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_SendUserDisconnect_DEPRECATED")]
		private static extern void _SendUserDisconnect_DEPRECATED(IntPtr self, SteamId steamIDUser);
#else
		private static void _SendUserDisconnect_DEPRECATED(IntPtr self, SteamId steamIDUser) { }
#endif

		internal void SendUserDisconnect_DEPRECATED(SteamId steamIDUser)
		{
			_SendUserDisconnect_DEPRECATED(Self, steamIDUser);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamGameServer_BUpdateUserData")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BUpdateUserData(IntPtr self, SteamId steamIDUser, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchPlayerName, uint uScore);
#else
		private static bool _BUpdateUserData(IntPtr self, SteamId steamIDUser, string pchPlayerName, uint uScore) => default;
#endif

		internal bool BUpdateUserData(SteamId steamIDUser, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchPlayerName, uint uScore)
		{
			return _BUpdateUserData(Self, steamIDUser, pchPlayerName, uScore);
		}
	}
}

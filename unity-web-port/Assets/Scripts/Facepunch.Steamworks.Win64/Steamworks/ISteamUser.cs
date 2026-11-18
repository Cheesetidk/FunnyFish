using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamUser : SteamInterface
	{
		internal ISteamUser(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamUser_v023();
#else
		internal static IntPtr SteamAPI_SteamUser_v023() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamUser_v023();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetHSteamUser")]
		private static extern HSteamUser _GetHSteamUser(IntPtr self);
#else
		private static HSteamUser _GetHSteamUser(IntPtr self) => default;
#endif

		internal HSteamUser GetHSteamUser()
		{
			return _GetHSteamUser(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BLoggedOn")]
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
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetSteamID")]
		private static extern SteamId _GetSteamID(IntPtr self);
#else
		private static SteamId _GetSteamID(IntPtr self) => default;
#endif

		internal SteamId GetSteamID()
		{
			return _GetSteamID(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_InitiateGameConnection_DEPRECATED")]
		private static extern int _InitiateGameConnection_DEPRECATED(IntPtr self, IntPtr pAuthBlob, int cbMaxAuthBlob, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer, [MarshalAs(UnmanagedType.U1)] bool bSecure);
#else
		private static int _InitiateGameConnection_DEPRECATED(IntPtr self, IntPtr pAuthBlob, int cbMaxAuthBlob, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer, bool bSecure) => default;
#endif

		internal int InitiateGameConnection_DEPRECATED(IntPtr pAuthBlob, int cbMaxAuthBlob, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer, [MarshalAs(UnmanagedType.U1)] bool bSecure)
		{
			return _InitiateGameConnection_DEPRECATED(Self, pAuthBlob, cbMaxAuthBlob, steamIDGameServer, unIPServer, usPortServer, bSecure);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_TerminateGameConnection_DEPRECATED")]
		private static extern void _TerminateGameConnection_DEPRECATED(IntPtr self, uint unIPServer, ushort usPortServer);
#else
		private static void _TerminateGameConnection_DEPRECATED(IntPtr self, uint unIPServer, ushort usPortServer) { }
#endif

		internal void TerminateGameConnection_DEPRECATED(uint unIPServer, ushort usPortServer)
		{
			_TerminateGameConnection_DEPRECATED(Self, unIPServer, usPortServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_TrackAppUsageEvent")]
		private static extern void _TrackAppUsageEvent(IntPtr self, GameId gameID, int eAppUsageEvent, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchExtraInfo);
#else
		private static void _TrackAppUsageEvent(IntPtr self, GameId gameID, int eAppUsageEvent, string pchExtraInfo) { }
#endif

		internal void TrackAppUsageEvent(GameId gameID, int eAppUsageEvent, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchExtraInfo)
		{
			_TrackAppUsageEvent(Self, gameID, eAppUsageEvent, pchExtraInfo);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetUserDataFolder")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetUserDataFolder(IntPtr self, IntPtr pchBuffer, int cubBuffer);
#else
		private static bool _GetUserDataFolder(IntPtr self, IntPtr pchBuffer, int cubBuffer) => default;
#endif

		internal bool GetUserDataFolder(out string pchBuffer)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			bool result = _GetUserDataFolder(Self, m, 32768);
			pchBuffer = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_StartVoiceRecording")]
		private static extern void _StartVoiceRecording(IntPtr self);
#else
		private static void _StartVoiceRecording(IntPtr self) { }
#endif

		internal void StartVoiceRecording()
		{
			_StartVoiceRecording(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_StopVoiceRecording")]
		private static extern void _StopVoiceRecording(IntPtr self);
#else
		private static void _StopVoiceRecording(IntPtr self) { }
#endif

		internal void StopVoiceRecording()
		{
			_StopVoiceRecording(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetAvailableVoice")]
		private static extern VoiceResult _GetAvailableVoice(IntPtr self, ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);
#else
		private static VoiceResult _GetAvailableVoice(IntPtr self, ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) => default;
#endif

		internal VoiceResult GetAvailableVoice(ref uint pcbCompressed, ref uint pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated)
		{
			return _GetAvailableVoice(Self, ref pcbCompressed, ref pcbUncompressed_Deprecated, nUncompressedVoiceDesiredSampleRate_Deprecated);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetVoice")]
		private static extern VoiceResult _GetVoice(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, [MarshalAs(UnmanagedType.U1)] bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated);
#else
		private static VoiceResult _GetVoice(IntPtr self, bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) => default;
#endif

		internal VoiceResult GetVoice([MarshalAs(UnmanagedType.U1)] bool bWantCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, [MarshalAs(UnmanagedType.U1)] bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, ref uint nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated)
		{
			return _GetVoice(Self, bWantCompressed, pDestBuffer, cbDestBufferSize, ref nBytesWritten, bWantUncompressed_Deprecated, pUncompressedDestBuffer_Deprecated, cbUncompressedDestBufferSize_Deprecated, ref nUncompressBytesWritten_Deprecated, nUncompressedVoiceDesiredSampleRate_Deprecated);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_DecompressVoice")]
		private static extern VoiceResult _DecompressVoice(IntPtr self, IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate);
#else
		private static VoiceResult _DecompressVoice(IntPtr self, IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate) => default;
#endif

		internal VoiceResult DecompressVoice(IntPtr pCompressed, uint cbCompressed, IntPtr pDestBuffer, uint cbDestBufferSize, ref uint nBytesWritten, uint nDesiredSampleRate)
		{
			return _DecompressVoice(Self, pCompressed, cbCompressed, pDestBuffer, cbDestBufferSize, ref nBytesWritten, nDesiredSampleRate);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetVoiceOptimalSampleRate")]
		private static extern uint _GetVoiceOptimalSampleRate(IntPtr self);
#else
		private static uint _GetVoiceOptimalSampleRate(IntPtr self) => default;
#endif

		internal uint GetVoiceOptimalSampleRate()
		{
			return _GetVoiceOptimalSampleRate(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetAuthSessionTicket")]
		private static extern HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSteamNetworkingIdentity);
#else
		private static HAuthTicket _GetAuthSessionTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSteamNetworkingIdentity) => default;
#endif

		internal HAuthTicket GetAuthSessionTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket, ref NetIdentity pSteamNetworkingIdentity)
		{
			return _GetAuthSessionTicket(Self, pTicket, cbMaxTicket, ref pcbTicket, ref pSteamNetworkingIdentity);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetAuthTicketForWebApi")]
		private static extern HAuthTicket _GetAuthTicketForWebApi(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchIdentity);
#else
		private static HAuthTicket _GetAuthTicketForWebApi(IntPtr self, string pchIdentity) => default;
#endif

		internal HAuthTicket GetAuthTicketForWebApi([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchIdentity)
		{
			return _GetAuthTicketForWebApi(Self, pchIdentity);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BeginAuthSession")]
		private static extern BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID);
#else
		private static BeginAuthResult _BeginAuthSession(IntPtr self, IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID) => default;
#endif

		internal BeginAuthResult BeginAuthSession(IntPtr pAuthTicket, int cbAuthTicket, SteamId steamID)
		{
			return _BeginAuthSession(Self, pAuthTicket, cbAuthTicket, steamID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_EndAuthSession")]
		private static extern void _EndAuthSession(IntPtr self, SteamId steamID);
#else
		private static void _EndAuthSession(IntPtr self, SteamId steamID) { }
#endif

		internal void EndAuthSession(SteamId steamID)
		{
			_EndAuthSession(Self, steamID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_CancelAuthTicket")]
		private static extern void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket);
#else
		private static void _CancelAuthTicket(IntPtr self, HAuthTicket hAuthTicket) { }
#endif

		internal void CancelAuthTicket(HAuthTicket hAuthTicket)
		{
			_CancelAuthTicket(Self, hAuthTicket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_UserHasLicenseForApp")]
		private static extern UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID);
#else
		private static UserHasLicenseForAppResult _UserHasLicenseForApp(IntPtr self, SteamId steamID, AppId appID) => default;
#endif

		internal UserHasLicenseForAppResult UserHasLicenseForApp(SteamId steamID, AppId appID)
		{
			return _UserHasLicenseForApp(Self, steamID, appID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BIsBehindNAT")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsBehindNAT(IntPtr self);
#else
		private static bool _BIsBehindNAT(IntPtr self) => default;
#endif

		internal bool BIsBehindNAT()
		{
			return _BIsBehindNAT(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_AdvertiseGame")]
		private static extern void _AdvertiseGame(IntPtr self, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer);
#else
		private static void _AdvertiseGame(IntPtr self, SteamId steamIDGameServer, uint unIPServer, ushort usPortServer) { }
#endif

		internal void AdvertiseGame(SteamId steamIDGameServer, uint unIPServer, ushort usPortServer)
		{
			_AdvertiseGame(Self, steamIDGameServer, unIPServer, usPortServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_RequestEncryptedAppTicket")]
		private static extern SteamAPICall_t _RequestEncryptedAppTicket(IntPtr self, IntPtr pDataToInclude, int cbDataToInclude);
#else
		private static SteamAPICall_t _RequestEncryptedAppTicket(IntPtr self, IntPtr pDataToInclude, int cbDataToInclude) => default;
#endif

		internal CallResult<EncryptedAppTicketResponse_t> RequestEncryptedAppTicket(IntPtr pDataToInclude, int cbDataToInclude)
		{
			return new CallResult<EncryptedAppTicketResponse_t>(_RequestEncryptedAppTicket(Self, pDataToInclude, cbDataToInclude), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetEncryptedAppTicket")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetEncryptedAppTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket);
#else
		private static bool _GetEncryptedAppTicket(IntPtr self, IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket) => default;
#endif

		internal bool GetEncryptedAppTicket(IntPtr pTicket, int cbMaxTicket, ref uint pcbTicket)
		{
			return _GetEncryptedAppTicket(Self, pTicket, cbMaxTicket, ref pcbTicket);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetGameBadgeLevel")]
		private static extern int _GetGameBadgeLevel(IntPtr self, int nSeries, [MarshalAs(UnmanagedType.U1)] bool bFoil);
#else
		private static int _GetGameBadgeLevel(IntPtr self, int nSeries, bool bFoil) => default;
#endif

		internal int GetGameBadgeLevel(int nSeries, [MarshalAs(UnmanagedType.U1)] bool bFoil)
		{
			return _GetGameBadgeLevel(Self, nSeries, bFoil);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetPlayerSteamLevel")]
		private static extern int _GetPlayerSteamLevel(IntPtr self);
#else
		private static int _GetPlayerSteamLevel(IntPtr self) => default;
#endif

		internal int GetPlayerSteamLevel()
		{
			return _GetPlayerSteamLevel(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_RequestStoreAuthURL")]
		private static extern SteamAPICall_t _RequestStoreAuthURL(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchRedirectURL);
#else
		private static SteamAPICall_t _RequestStoreAuthURL(IntPtr self, string pchRedirectURL) => default;
#endif

		internal CallResult<StoreAuthURLResponse_t> RequestStoreAuthURL([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchRedirectURL)
		{
			return new CallResult<StoreAuthURLResponse_t>(_RequestStoreAuthURL(Self, pchRedirectURL), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BIsPhoneVerified")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsPhoneVerified(IntPtr self);
#else
		private static bool _BIsPhoneVerified(IntPtr self) => default;
#endif

		internal bool BIsPhoneVerified()
		{
			return _BIsPhoneVerified(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BIsTwoFactorEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsTwoFactorEnabled(IntPtr self);
#else
		private static bool _BIsTwoFactorEnabled(IntPtr self) => default;
#endif

		internal bool BIsTwoFactorEnabled()
		{
			return _BIsTwoFactorEnabled(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BIsPhoneIdentifying")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsPhoneIdentifying(IntPtr self);
#else
		private static bool _BIsPhoneIdentifying(IntPtr self) => default;
#endif

		internal bool BIsPhoneIdentifying()
		{
			return _BIsPhoneIdentifying(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BIsPhoneRequiringVerification")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsPhoneRequiringVerification(IntPtr self);
#else
		private static bool _BIsPhoneRequiringVerification(IntPtr self) => default;
#endif

		internal bool BIsPhoneRequiringVerification()
		{
			return _BIsPhoneRequiringVerification(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetMarketEligibility")]
		private static extern SteamAPICall_t _GetMarketEligibility(IntPtr self);
#else
		private static SteamAPICall_t _GetMarketEligibility(IntPtr self) => default;
#endif

		internal CallResult<MarketEligibilityResponse_t> GetMarketEligibility()
		{
			return new CallResult<MarketEligibilityResponse_t>(_GetMarketEligibility(Self), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_GetDurationControl")]
		private static extern SteamAPICall_t _GetDurationControl(IntPtr self);
#else
		private static SteamAPICall_t _GetDurationControl(IntPtr self) => default;
#endif

		internal CallResult<DurationControl_t> GetDurationControl()
		{
			return new CallResult<DurationControl_t>(_GetDurationControl(Self), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUser_BSetDurationControlOnlineState")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BSetDurationControlOnlineState(IntPtr self, DurationControlOnlineState eNewState);
#else
		private static bool _BSetDurationControlOnlineState(IntPtr self, DurationControlOnlineState eNewState) => default;
#endif

		internal bool BSetDurationControlOnlineState(DurationControlOnlineState eNewState)
		{
			return _BSetDurationControlOnlineState(Self, eNewState);
		}
	}
}

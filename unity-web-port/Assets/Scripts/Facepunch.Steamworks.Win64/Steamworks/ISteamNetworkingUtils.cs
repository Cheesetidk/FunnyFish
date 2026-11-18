using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamNetworkingUtils : SteamInterface
	{
		internal ISteamNetworkingUtils(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamNetworkingUtils_SteamAPI_v004();
#else
		internal static IntPtr SteamAPI_SteamNetworkingUtils_SteamAPI_v004() => default;
#endif

		public override IntPtr GetGlobalInterfacePointer()
		{
			return SteamAPI_SteamNetworkingUtils_SteamAPI_v004();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_AllocateMessage")]
		private unsafe static extern NetMsg* _AllocateMessage(IntPtr self, int cbAllocateBuffer);
#else
		private unsafe static NetMsg* _AllocateMessage(IntPtr self, int cbAllocateBuffer) => null;
#endif

		internal unsafe NetMsg* AllocateMessage(int cbAllocateBuffer)
		{
			return _AllocateMessage(Self, cbAllocateBuffer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_InitRelayNetworkAccess")]
		private static extern void _InitRelayNetworkAccess(IntPtr self);
#else
		private static void _InitRelayNetworkAccess(IntPtr self) { }
#endif

		internal void InitRelayNetworkAccess()
		{
			_InitRelayNetworkAccess(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetRelayNetworkStatus")]
		private static extern SteamNetworkingAvailability _GetRelayNetworkStatus(IntPtr self, ref SteamRelayNetworkStatus_t pDetails);
#else
		private static SteamNetworkingAvailability _GetRelayNetworkStatus(IntPtr self, ref SteamRelayNetworkStatus_t pDetails) => default;
#endif

		internal SteamNetworkingAvailability GetRelayNetworkStatus(ref SteamRelayNetworkStatus_t pDetails)
		{
			return _GetRelayNetworkStatus(Self, ref pDetails);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetLocalPingLocation")]
		private static extern float _GetLocalPingLocation(IntPtr self, ref NetPingLocation result);
#else
		private static float _GetLocalPingLocation(IntPtr self, ref NetPingLocation result) => default;
#endif

		internal float GetLocalPingLocation(ref NetPingLocation result)
		{
			return _GetLocalPingLocation(Self, ref result);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_EstimatePingTimeBetweenTwoLocations")]
		private static extern int _EstimatePingTimeBetweenTwoLocations(IntPtr self, ref NetPingLocation location1, ref NetPingLocation location2);
#else
		private static int _EstimatePingTimeBetweenTwoLocations(IntPtr self, ref NetPingLocation location1, ref NetPingLocation location2) => default;
#endif

		internal int EstimatePingTimeBetweenTwoLocations(ref NetPingLocation location1, ref NetPingLocation location2)
		{
			return _EstimatePingTimeBetweenTwoLocations(Self, ref location1, ref location2);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_EstimatePingTimeFromLocalHost")]
		private static extern int _EstimatePingTimeFromLocalHost(IntPtr self, ref NetPingLocation remoteLocation);
#else
		private static int _EstimatePingTimeFromLocalHost(IntPtr self, ref NetPingLocation remoteLocation) => default;
#endif

		internal int EstimatePingTimeFromLocalHost(ref NetPingLocation remoteLocation)
		{
			return _EstimatePingTimeFromLocalHost(Self, ref remoteLocation);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_ConvertPingLocationToString")]
		private static extern void _ConvertPingLocationToString(IntPtr self, ref NetPingLocation location, IntPtr pszBuf, int cchBufSize);
#else
		private static void _ConvertPingLocationToString(IntPtr self, ref NetPingLocation location, IntPtr pszBuf, int cchBufSize) { }
#endif

		internal void ConvertPingLocationToString(ref NetPingLocation location, out string pszBuf)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			_ConvertPingLocationToString(Self, ref location, m, 32768);
			pszBuf = Helpers.MemoryToString(m);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_ParsePingLocationString")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ParsePingLocationString(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszString, ref NetPingLocation result);
#else
		private static bool _ParsePingLocationString(IntPtr self, string pszString, ref NetPingLocation result) => default;
#endif

		internal bool ParsePingLocationString([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszString, ref NetPingLocation result)
		{
			return _ParsePingLocationString(Self, pszString, ref result);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_CheckPingDataUpToDate")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CheckPingDataUpToDate(IntPtr self, float flMaxAgeSeconds);
#else
		private static bool _CheckPingDataUpToDate(IntPtr self, float flMaxAgeSeconds) => default;
#endif

		internal bool CheckPingDataUpToDate(float flMaxAgeSeconds)
		{
			return _CheckPingDataUpToDate(Self, flMaxAgeSeconds);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetPingToDataCenter")]
		private static extern int _GetPingToDataCenter(IntPtr self, SteamNetworkingPOPID popID, ref SteamNetworkingPOPID pViaRelayPoP);
#else
		private static int _GetPingToDataCenter(IntPtr self, SteamNetworkingPOPID popID, ref SteamNetworkingPOPID pViaRelayPoP) => default;
#endif

		internal int GetPingToDataCenter(SteamNetworkingPOPID popID, ref SteamNetworkingPOPID pViaRelayPoP)
		{
			return _GetPingToDataCenter(Self, popID, ref pViaRelayPoP);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetDirectPingToPOP")]
		private static extern int _GetDirectPingToPOP(IntPtr self, SteamNetworkingPOPID popID);
#else
		private static int _GetDirectPingToPOP(IntPtr self, SteamNetworkingPOPID popID) => default;
#endif

		internal int GetDirectPingToPOP(SteamNetworkingPOPID popID)
		{
			return _GetDirectPingToPOP(Self, popID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetPOPCount")]
		private static extern int _GetPOPCount(IntPtr self);
#else
		private static int _GetPOPCount(IntPtr self) => default;
#endif

		internal int GetPOPCount()
		{
			return _GetPOPCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetPOPList")]
		private static extern int _GetPOPList(IntPtr self, ref SteamNetworkingPOPID list, int nListSz);
#else
		private static int _GetPOPList(IntPtr self, ref SteamNetworkingPOPID list, int nListSz) => default;
#endif

		internal int GetPOPList(ref SteamNetworkingPOPID list, int nListSz)
		{
			return _GetPOPList(Self, ref list, nListSz);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetLocalTimestamp")]
		private static extern long _GetLocalTimestamp(IntPtr self);
#else
		private static long _GetLocalTimestamp(IntPtr self) => default;
#endif

		internal long GetLocalTimestamp()
		{
			return _GetLocalTimestamp(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetDebugOutputFunction")]
		private static extern void _SetDebugOutputFunction(IntPtr self, NetDebugOutput eDetailLevel, NetDebugFunc pfnFunc);
#else
		private static void _SetDebugOutputFunction(IntPtr self, NetDebugOutput eDetailLevel, NetDebugFunc pfnFunc) { }
#endif

		internal void SetDebugOutputFunction(NetDebugOutput eDetailLevel, NetDebugFunc pfnFunc)
		{
			_SetDebugOutputFunction(Self, eDetailLevel, pfnFunc);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_IsFakeIPv4")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsFakeIPv4(IntPtr self, uint nIPv4);
#else
		private static bool _IsFakeIPv4(IntPtr self, uint nIPv4) => default;
#endif

		internal bool IsFakeIPv4(uint nIPv4)
		{
			return _IsFakeIPv4(Self, nIPv4);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetIPv4FakeIPType")]
		private static extern SteamNetworkingFakeIPType _GetIPv4FakeIPType(IntPtr self, uint nIPv4);
#else
		private static SteamNetworkingFakeIPType _GetIPv4FakeIPType(IntPtr self, uint nIPv4) => default;
#endif

		internal SteamNetworkingFakeIPType GetIPv4FakeIPType(uint nIPv4)
		{
			return _GetIPv4FakeIPType(Self, nIPv4);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetRealIdentityForFakeIP")]
		private static extern Result _GetRealIdentityForFakeIP(IntPtr self, ref NetAddress fakeIP, [In][Out] NetIdentity[] pOutRealIdentity);
#else
		private static Result _GetRealIdentityForFakeIP(IntPtr self, ref NetAddress fakeIP, NetIdentity[] pOutRealIdentity) => default;
#endif

		internal Result GetRealIdentityForFakeIP(ref NetAddress fakeIP, [In][Out] NetIdentity[] pOutRealIdentity)
		{
			return _GetRealIdentityForFakeIP(Self, ref fakeIP, pOutRealIdentity);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueInt32")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalConfigValueInt32(IntPtr self, NetConfig eValue, int val);
#else
		private static bool _SetGlobalConfigValueInt32(IntPtr self, NetConfig eValue, int val) => default;
#endif

		internal bool SetGlobalConfigValueInt32(NetConfig eValue, int val)
		{
			return _SetGlobalConfigValueInt32(Self, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueFloat")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalConfigValueFloat(IntPtr self, NetConfig eValue, float val);
#else
		private static bool _SetGlobalConfigValueFloat(IntPtr self, NetConfig eValue, float val) => default;
#endif

		internal bool SetGlobalConfigValueFloat(NetConfig eValue, float val)
		{
			return _SetGlobalConfigValueFloat(Self, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValueString")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalConfigValueString(IntPtr self, NetConfig eValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string val);
#else
		private static bool _SetGlobalConfigValueString(IntPtr self, NetConfig eValue, string val) => default;
#endif

		internal bool SetGlobalConfigValueString(NetConfig eValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string val)
		{
			return _SetGlobalConfigValueString(Self, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalConfigValuePtr")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalConfigValuePtr(IntPtr self, NetConfig eValue, IntPtr val);
#else
		private static bool _SetGlobalConfigValuePtr(IntPtr self, NetConfig eValue, IntPtr val) => default;
#endif

		internal bool SetGlobalConfigValuePtr(NetConfig eValue, IntPtr val)
		{
			return _SetGlobalConfigValuePtr(Self, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueInt32")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConnectionConfigValueInt32(IntPtr self, Connection hConn, NetConfig eValue, int val);
#else
		private static bool _SetConnectionConfigValueInt32(IntPtr self, Connection hConn, NetConfig eValue, int val) => default;
#endif

		internal bool SetConnectionConfigValueInt32(Connection hConn, NetConfig eValue, int val)
		{
			return _SetConnectionConfigValueInt32(Self, hConn, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueFloat")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConnectionConfigValueFloat(IntPtr self, Connection hConn, NetConfig eValue, float val);
#else
		private static bool _SetConnectionConfigValueFloat(IntPtr self, Connection hConn, NetConfig eValue, float val) => default;
#endif

		internal bool SetConnectionConfigValueFloat(Connection hConn, NetConfig eValue, float val)
		{
			return _SetConnectionConfigValueFloat(Self, hConn, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetConnectionConfigValueString")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConnectionConfigValueString(IntPtr self, Connection hConn, NetConfig eValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string val);
#else
		private static bool _SetConnectionConfigValueString(IntPtr self, Connection hConn, NetConfig eValue, string val) => default;
#endif

		internal bool SetConnectionConfigValueString(Connection hConn, NetConfig eValue, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string val)
		{
			return _SetConnectionConfigValueString(Self, hConn, eValue, val);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetConnectionStatusChanged")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_SteamNetConnectionStatusChanged(IntPtr self, FnSteamNetConnectionStatusChanged fnCallback);
#else
		private static bool _SetGlobalCallback_SteamNetConnectionStatusChanged(IntPtr self, FnSteamNetConnectionStatusChanged fnCallback) => default;
#endif

		internal bool SetGlobalCallback_SteamNetConnectionStatusChanged(FnSteamNetConnectionStatusChanged fnCallback)
		{
			return _SetGlobalCallback_SteamNetConnectionStatusChanged(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamNetAuthenticationStatusChanged")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_SteamNetAuthenticationStatusChanged(IntPtr self, FnSteamNetAuthenticationStatusChanged fnCallback);
#else
		private static bool _SetGlobalCallback_SteamNetAuthenticationStatusChanged(IntPtr self, FnSteamNetAuthenticationStatusChanged fnCallback) => default;
#endif

		internal bool SetGlobalCallback_SteamNetAuthenticationStatusChanged(FnSteamNetAuthenticationStatusChanged fnCallback)
		{
			return _SetGlobalCallback_SteamNetAuthenticationStatusChanged(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_SteamRelayNetworkStatusChanged")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_SteamRelayNetworkStatusChanged(IntPtr self, FnSteamRelayNetworkStatusChanged fnCallback);
#else
		private static bool _SetGlobalCallback_SteamRelayNetworkStatusChanged(IntPtr self, FnSteamRelayNetworkStatusChanged fnCallback) => default;
#endif

		internal bool SetGlobalCallback_SteamRelayNetworkStatusChanged(FnSteamRelayNetworkStatusChanged fnCallback)
		{
			return _SetGlobalCallback_SteamRelayNetworkStatusChanged(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_FakeIPResult")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_FakeIPResult(IntPtr self, FnSteamNetworkingFakeIPResult fnCallback);
#else
		private static bool _SetGlobalCallback_FakeIPResult(IntPtr self, FnSteamNetworkingFakeIPResult fnCallback) => default;
#endif

		internal bool SetGlobalCallback_FakeIPResult(FnSteamNetworkingFakeIPResult fnCallback)
		{
			return _SetGlobalCallback_FakeIPResult(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionRequest")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_MessagesSessionRequest(IntPtr self, FnSteamNetworkingMessagesSessionRequest fnCallback);
#else
		private static bool _SetGlobalCallback_MessagesSessionRequest(IntPtr self, FnSteamNetworkingMessagesSessionRequest fnCallback) => default;
#endif

		internal bool SetGlobalCallback_MessagesSessionRequest(FnSteamNetworkingMessagesSessionRequest fnCallback)
		{
			return _SetGlobalCallback_MessagesSessionRequest(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetGlobalCallback_MessagesSessionFailed")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetGlobalCallback_MessagesSessionFailed(IntPtr self, FnSteamNetworkingMessagesSessionFailed fnCallback);
#else
		private static bool _SetGlobalCallback_MessagesSessionFailed(IntPtr self, FnSteamNetworkingMessagesSessionFailed fnCallback) => default;
#endif

		internal bool SetGlobalCallback_MessagesSessionFailed(FnSteamNetworkingMessagesSessionFailed fnCallback)
		{
			return _SetGlobalCallback_MessagesSessionFailed(Self, fnCallback);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetConfigValue")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, NetConfigType eDataType, IntPtr pArg);
#else
		private static bool _SetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, NetConfigType eDataType, IntPtr pArg) => default;
#endif

		internal bool SetConfigValue(NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, NetConfigType eDataType, IntPtr pArg)
		{
			return _SetConfigValue(Self, eValue, eScopeType, scopeObj, eDataType, pArg);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SetConfigValueStruct")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetConfigValueStruct(IntPtr self, ref NetKeyValue opt, NetConfigScope eScopeType, IntPtr scopeObj);
#else
		private static bool _SetConfigValueStruct(IntPtr self, ref NetKeyValue opt, NetConfigScope eScopeType, IntPtr scopeObj) => default;
#endif

		internal bool SetConfigValueStruct(ref NetKeyValue opt, NetConfigScope eScopeType, IntPtr scopeObj)
		{
			return _SetConfigValueStruct(Self, ref opt, eScopeType, scopeObj);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetConfigValue")]
		private static extern NetConfigResult _GetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, ref NetConfigType pOutDataType, IntPtr pResult, ref UIntPtr cbResult);
#else
		private static NetConfigResult _GetConfigValue(IntPtr self, NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, ref NetConfigType pOutDataType, IntPtr pResult, ref UIntPtr cbResult) => default;
#endif

		internal NetConfigResult GetConfigValue(NetConfig eValue, NetConfigScope eScopeType, IntPtr scopeObj, ref NetConfigType pOutDataType, IntPtr pResult, ref UIntPtr cbResult)
		{
			return _GetConfigValue(Self, eValue, eScopeType, scopeObj, ref pOutDataType, pResult, ref cbResult);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_GetConfigValueInfo")]
		private static extern Utf8StringPointer _GetConfigValueInfo(IntPtr self, NetConfig eValue, ref NetConfigType pOutDataType, [In][Out] NetConfigScope[] pOutScope);
#else
		private static Utf8StringPointer _GetConfigValueInfo(IntPtr self, NetConfig eValue, ref NetConfigType pOutDataType, NetConfigScope[] pOutScope) => default;
#endif

		internal string GetConfigValueInfo(NetConfig eValue, ref NetConfigType pOutDataType, [In][Out] NetConfigScope[] pOutScope)
		{
			return _GetConfigValueInfo(Self, eValue, ref pOutDataType, pOutScope);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_IterateGenericEditableConfigValues")]
		private static extern NetConfig _IterateGenericEditableConfigValues(IntPtr self, NetConfig eCurrent, [MarshalAs(UnmanagedType.U1)] bool bEnumerateDevVars);
#else
		private static NetConfig _IterateGenericEditableConfigValues(IntPtr self, NetConfig eCurrent, bool bEnumerateDevVars) => default;
#endif

		internal NetConfig IterateGenericEditableConfigValues(NetConfig eCurrent, [MarshalAs(UnmanagedType.U1)] bool bEnumerateDevVars)
		{
			return _IterateGenericEditableConfigValues(Self, eCurrent, bEnumerateDevVars);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ToString")]
		private static extern void _SteamNetworkingIPAddr_ToString(IntPtr self, ref NetAddress addr, IntPtr buf, uint cbBuf, [MarshalAs(UnmanagedType.U1)] bool bWithPort);
#else
		private static void _SteamNetworkingIPAddr_ToString(IntPtr self, ref NetAddress addr, IntPtr buf, uint cbBuf, bool bWithPort) { }
#endif

		internal void SteamNetworkingIPAddr_ToString(ref NetAddress addr, out string buf, [MarshalAs(UnmanagedType.U1)] bool bWithPort)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			_SteamNetworkingIPAddr_ToString(Self, ref addr, m, 32768u, bWithPort);
			buf = Helpers.MemoryToString(m);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_ParseString")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SteamNetworkingIPAddr_ParseString(IntPtr self, ref NetAddress pAddr, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszStr);
#else
		private static bool _SteamNetworkingIPAddr_ParseString(IntPtr self, ref NetAddress pAddr, string pszStr) => default;
#endif

		internal bool SteamNetworkingIPAddr_ParseString(ref NetAddress pAddr, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszStr)
		{
			return _SteamNetworkingIPAddr_ParseString(Self, ref pAddr, pszStr);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SteamNetworkingIPAddr_GetFakeIPType")]
		private static extern SteamNetworkingFakeIPType _SteamNetworkingIPAddr_GetFakeIPType(IntPtr self, ref NetAddress addr);
#else
		private static SteamNetworkingFakeIPType _SteamNetworkingIPAddr_GetFakeIPType(IntPtr self, ref NetAddress addr) => default;
#endif

		internal SteamNetworkingFakeIPType SteamNetworkingIPAddr_GetFakeIPType(ref NetAddress addr)
		{
			return _SteamNetworkingIPAddr_GetFakeIPType(Self, ref addr);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ToString")]
		private static extern void _SteamNetworkingIdentity_ToString(IntPtr self, ref NetIdentity identity, IntPtr buf, uint cbBuf);
#else
		private static void _SteamNetworkingIdentity_ToString(IntPtr self, ref NetIdentity identity, IntPtr buf, uint cbBuf) { }
#endif

		internal void SteamNetworkingIdentity_ToString(ref NetIdentity identity, out string buf)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			_SteamNetworkingIdentity_ToString(Self, ref identity, m, 32768u);
			buf = Helpers.MemoryToString(m);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamNetworkingUtils_SteamNetworkingIdentity_ParseString")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SteamNetworkingIdentity_ParseString(IntPtr self, ref NetIdentity pIdentity, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszStr);
#else
		private static bool _SteamNetworkingIdentity_ParseString(IntPtr self, ref NetIdentity pIdentity, string pszStr) => default;
#endif

		internal bool SteamNetworkingIdentity_ParseString(ref NetIdentity pIdentity, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pszStr)
		{
			return _SteamNetworkingIdentity_ParseString(Self, ref pIdentity, pszStr);
		}
	}
}

using System;
using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal class ISteamUtils : SteamInterface
	{
		internal ISteamUtils(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamUtils_v010();
#else
		internal static IntPtr SteamAPI_SteamUtils_v010() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamUtils_v010();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamGameServerUtils_v010();
#else
		internal static IntPtr SteamAPI_SteamGameServerUtils_v010() => default;
#endif

		public override IntPtr GetServerInterfacePointer()
		{
			return SteamAPI_SteamGameServerUtils_v010();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceAppActive")]
		private static extern uint _GetSecondsSinceAppActive(IntPtr self);
#else
		private static uint _GetSecondsSinceAppActive(IntPtr self) => default;
#endif

		internal uint GetSecondsSinceAppActive()
		{
			return _GetSecondsSinceAppActive(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetSecondsSinceComputerActive")]
		private static extern uint _GetSecondsSinceComputerActive(IntPtr self);
#else
		private static uint _GetSecondsSinceComputerActive(IntPtr self) => default;
#endif

		internal uint GetSecondsSinceComputerActive()
		{
			return _GetSecondsSinceComputerActive(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetConnectedUniverse")]
		private static extern Universe _GetConnectedUniverse(IntPtr self);
#else
		private static Universe _GetConnectedUniverse(IntPtr self) => default;
#endif

		internal Universe GetConnectedUniverse()
		{
			return _GetConnectedUniverse(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetServerRealTime")]
		private static extern uint _GetServerRealTime(IntPtr self);
#else
		private static uint _GetServerRealTime(IntPtr self) => default;
#endif

		internal uint GetServerRealTime()
		{
			return _GetServerRealTime(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetIPCountry")]
		private static extern Utf8StringPointer _GetIPCountry(IntPtr self);
#else
		private static Utf8StringPointer _GetIPCountry(IntPtr self) => default;
#endif

		internal string GetIPCountry()
		{
			return _GetIPCountry(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetImageSize")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetImageSize(IntPtr self, int iImage, ref uint pnWidth, ref uint pnHeight);
#else
		private static bool _GetImageSize(IntPtr self, int iImage, ref uint pnWidth, ref uint pnHeight) => default;
#endif

		internal bool GetImageSize(int iImage, ref uint pnWidth, ref uint pnHeight)
		{
			return _GetImageSize(Self, iImage, ref pnWidth, ref pnHeight);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetImageRGBA")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetImageRGBA(IntPtr self, int iImage, [In][Out] byte[] pubDest, int nDestBufferSize);
#else
		private static bool _GetImageRGBA(IntPtr self, int iImage, byte[] pubDest, int nDestBufferSize) => default;
#endif

		internal bool GetImageRGBA(int iImage, [In][Out] byte[] pubDest, int nDestBufferSize)
		{
			return _GetImageRGBA(Self, iImage, pubDest, nDestBufferSize);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetCurrentBatteryPower")]
		private static extern byte _GetCurrentBatteryPower(IntPtr self);
#else
		private static byte _GetCurrentBatteryPower(IntPtr self) => default;
#endif

		internal byte GetCurrentBatteryPower()
		{
			return _GetCurrentBatteryPower(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetAppID")]
		private static extern uint _GetAppID(IntPtr self);
#else
		private static uint _GetAppID(IntPtr self) => default;
#endif

		internal uint GetAppID()
		{
			return _GetAppID(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationPosition")]
		private static extern void _SetOverlayNotificationPosition(IntPtr self, NotificationPosition eNotificationPosition);
#else
		private static void _SetOverlayNotificationPosition(IntPtr self, NotificationPosition eNotificationPosition) { }
#endif

		internal void SetOverlayNotificationPosition(NotificationPosition eNotificationPosition)
		{
			_SetOverlayNotificationPosition(Self, eNotificationPosition);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsAPICallCompleted")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsAPICallCompleted(IntPtr self, SteamAPICall_t hSteamAPICall, [MarshalAs(UnmanagedType.U1)] ref bool pbFailed);
#else
		private static bool _IsAPICallCompleted(IntPtr self, SteamAPICall_t hSteamAPICall, ref bool pbFailed) => default;
#endif

		internal bool IsAPICallCompleted(SteamAPICall_t hSteamAPICall, [MarshalAs(UnmanagedType.U1)] ref bool pbFailed)
		{
			return _IsAPICallCompleted(Self, hSteamAPICall, ref pbFailed);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetAPICallFailureReason")]
		private static extern SteamAPICallFailure _GetAPICallFailureReason(IntPtr self, SteamAPICall_t hSteamAPICall);
#else
		private static SteamAPICallFailure _GetAPICallFailureReason(IntPtr self, SteamAPICall_t hSteamAPICall) => default;
#endif

		internal SteamAPICallFailure GetAPICallFailureReason(SteamAPICall_t hSteamAPICall)
		{
			return _GetAPICallFailureReason(Self, hSteamAPICall);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetAPICallResult")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetAPICallResult(IntPtr self, SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, [MarshalAs(UnmanagedType.U1)] ref bool pbFailed);
#else
		private static bool _GetAPICallResult(IntPtr self, SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, ref bool pbFailed) => default;
#endif

		internal bool GetAPICallResult(SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, [MarshalAs(UnmanagedType.U1)] ref bool pbFailed)
		{
			return _GetAPICallResult(Self, hSteamAPICall, pCallback, cubCallback, iCallbackExpected, ref pbFailed);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetIPCCallCount")]
		private static extern uint _GetIPCCallCount(IntPtr self);
#else
		private static uint _GetIPCCallCount(IntPtr self) => default;
#endif

		internal uint GetIPCCallCount()
		{
			return _GetIPCCallCount(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_SetWarningMessageHook")]
		private static extern void _SetWarningMessageHook(IntPtr self, IntPtr pFunction);
#else
		private static void _SetWarningMessageHook(IntPtr self, IntPtr pFunction) { }
#endif

		internal void SetWarningMessageHook(IntPtr pFunction)
		{
			_SetWarningMessageHook(Self, pFunction);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsOverlayEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsOverlayEnabled(IntPtr self);
#else
		private static bool _IsOverlayEnabled(IntPtr self) => default;
#endif

		internal bool IsOverlayEnabled()
		{
			return _IsOverlayEnabled(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_BOverlayNeedsPresent")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BOverlayNeedsPresent(IntPtr self);
#else
		private static bool _BOverlayNeedsPresent(IntPtr self) => default;
#endif

		internal bool BOverlayNeedsPresent()
		{
			return _BOverlayNeedsPresent(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_CheckFileSignature")]
		private static extern SteamAPICall_t _CheckFileSignature(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string szFileName);
#else
		private static SteamAPICall_t _CheckFileSignature(IntPtr self, string szFileName) => default;
#endif

		internal CallResult<CheckFileSignature_t> CheckFileSignature([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string szFileName)
		{
			return new CallResult<CheckFileSignature_t>(_CheckFileSignature(Self, szFileName), base.IsServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_ShowGamepadTextInput")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ShowGamepadTextInput(IntPtr self, GamepadTextInputMode eInputMode, GamepadTextInputLineMode eLineInputMode, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchDescription, uint unCharMax, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchExistingText);
#else
		private static bool _ShowGamepadTextInput(IntPtr self, GamepadTextInputMode eInputMode, GamepadTextInputLineMode eLineInputMode, string pchDescription, uint unCharMax, string pchExistingText) => default;
#endif

		internal bool ShowGamepadTextInput(GamepadTextInputMode eInputMode, GamepadTextInputLineMode eLineInputMode, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchDescription, uint unCharMax, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchExistingText)
		{
			return _ShowGamepadTextInput(Self, eInputMode, eLineInputMode, pchDescription, unCharMax, pchExistingText);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextLength")]
		private static extern uint _GetEnteredGamepadTextLength(IntPtr self);
#else
		private static uint _GetEnteredGamepadTextLength(IntPtr self) => default;
#endif

		internal uint GetEnteredGamepadTextLength()
		{
			return _GetEnteredGamepadTextLength(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetEnteredGamepadTextInput")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _GetEnteredGamepadTextInput(IntPtr self, IntPtr pchText, uint cchText);
#else
		private static bool _GetEnteredGamepadTextInput(IntPtr self, IntPtr pchText, uint cchText) => default;
#endif

		internal bool GetEnteredGamepadTextInput(out string pchText)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			bool result = _GetEnteredGamepadTextInput(Self, m, 32768u);
			pchText = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetSteamUILanguage")]
		private static extern Utf8StringPointer _GetSteamUILanguage(IntPtr self);
#else
		private static Utf8StringPointer _GetSteamUILanguage(IntPtr self) => default;
#endif

		internal string GetSteamUILanguage()
		{
			return _GetSteamUILanguage(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsSteamRunningInVR")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsSteamRunningInVR(IntPtr self);
#else
		private static bool _IsSteamRunningInVR(IntPtr self) => default;
#endif

		internal bool IsSteamRunningInVR()
		{
			return _IsSteamRunningInVR(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_SetOverlayNotificationInset")]
		private static extern void _SetOverlayNotificationInset(IntPtr self, int nHorizontalInset, int nVerticalInset);
#else
		private static void _SetOverlayNotificationInset(IntPtr self, int nHorizontalInset, int nVerticalInset) { }
#endif

		internal void SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset)
		{
			_SetOverlayNotificationInset(Self, nHorizontalInset, nVerticalInset);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsSteamInBigPictureMode")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsSteamInBigPictureMode(IntPtr self);
#else
		private static bool _IsSteamInBigPictureMode(IntPtr self) => default;
#endif

		internal bool IsSteamInBigPictureMode()
		{
			return _IsSteamInBigPictureMode(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_StartVRDashboard")]
		private static extern void _StartVRDashboard(IntPtr self);
#else
		private static void _StartVRDashboard(IntPtr self) { }
#endif

		internal void StartVRDashboard()
		{
			_StartVRDashboard(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsVRHeadsetStreamingEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsVRHeadsetStreamingEnabled(IntPtr self);
#else
		private static bool _IsVRHeadsetStreamingEnabled(IntPtr self) => default;
#endif

		internal bool IsVRHeadsetStreamingEnabled()
		{
			return _IsVRHeadsetStreamingEnabled(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_SetVRHeadsetStreamingEnabled")]
		private static extern void _SetVRHeadsetStreamingEnabled(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bEnabled);
#else
		private static void _SetVRHeadsetStreamingEnabled(IntPtr self, bool bEnabled) { }
#endif

		internal void SetVRHeadsetStreamingEnabled([MarshalAs(UnmanagedType.U1)] bool bEnabled)
		{
			_SetVRHeadsetStreamingEnabled(Self, bEnabled);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsSteamChinaLauncher")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsSteamChinaLauncher(IntPtr self);
#else
		private static bool _IsSteamChinaLauncher(IntPtr self) => default;
#endif

		internal bool IsSteamChinaLauncher()
		{
			return _IsSteamChinaLauncher(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_InitFilterText")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _InitFilterText(IntPtr self, uint unFilterOptions);
#else
		private static bool _InitFilterText(IntPtr self, uint unFilterOptions) => default;
#endif

		internal bool InitFilterText(uint unFilterOptions)
		{
			return _InitFilterText(Self, unFilterOptions);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_FilterText")]
		private static extern int _FilterText(IntPtr self, TextFilteringContext eContext, SteamId sourceSteamID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchInputMessage, IntPtr pchOutFilteredText, uint nByteSizeOutFilteredText);
#else
		private static int _FilterText(IntPtr self, TextFilteringContext eContext, SteamId sourceSteamID, string pchInputMessage, IntPtr pchOutFilteredText, uint nByteSizeOutFilteredText) => default;
#endif

		internal int FilterText(TextFilteringContext eContext, SteamId sourceSteamID, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchInputMessage, out string pchOutFilteredText)
		{
			using Helpers.Memory m = Helpers.TakeMemory();
			int result = _FilterText(Self, eContext, sourceSteamID, pchInputMessage, m, 32768u);
			pchOutFilteredText = Helpers.MemoryToString(m);
			return result;
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_GetIPv6ConnectivityState")]
		private static extern SteamIPv6ConnectivityState _GetIPv6ConnectivityState(IntPtr self, SteamIPv6ConnectivityProtocol eProtocol);
#else
		private static SteamIPv6ConnectivityState _GetIPv6ConnectivityState(IntPtr self, SteamIPv6ConnectivityProtocol eProtocol) => default;
#endif

		internal SteamIPv6ConnectivityState GetIPv6ConnectivityState(SteamIPv6ConnectivityProtocol eProtocol)
		{
			return _GetIPv6ConnectivityState(Self, eProtocol);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_IsSteamRunningOnSteamDeck")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _IsSteamRunningOnSteamDeck(IntPtr self);
#else
		private static bool _IsSteamRunningOnSteamDeck(IntPtr self) => default;
#endif

		internal bool IsSteamRunningOnSteamDeck()
		{
			return _IsSteamRunningOnSteamDeck(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_ShowFloatingGamepadTextInput")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ShowFloatingGamepadTextInput(IntPtr self, TextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight);
#else
		private static bool _ShowFloatingGamepadTextInput(IntPtr self, TextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight) => default;
#endif

		internal bool ShowFloatingGamepadTextInput(TextInputMode eKeyboardMode, int nTextFieldXPosition, int nTextFieldYPosition, int nTextFieldWidth, int nTextFieldHeight)
		{
			return _ShowFloatingGamepadTextInput(Self, eKeyboardMode, nTextFieldXPosition, nTextFieldYPosition, nTextFieldWidth, nTextFieldHeight);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_SetGameLauncherMode")]
		private static extern void _SetGameLauncherMode(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bLauncherMode);
#else
		private static void _SetGameLauncherMode(IntPtr self, bool bLauncherMode) { }
#endif

		internal void SetGameLauncherMode([MarshalAs(UnmanagedType.U1)] bool bLauncherMode)
		{
			_SetGameLauncherMode(Self, bLauncherMode);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamUtils_DismissFloatingGamepadTextInput")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _DismissFloatingGamepadTextInput(IntPtr self);
#else
		private static bool _DismissFloatingGamepadTextInput(IntPtr self) => default;
#endif

		internal bool DismissFloatingGamepadTextInput()
		{
			return _DismissFloatingGamepadTextInput(Self);
		}
	}
}

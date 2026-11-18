using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	internal class ISteamMusicRemote : SteamInterface
	{
		internal ISteamMusicRemote(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamMusicRemote_v001();
#else
		internal static IntPtr SteamAPI_SteamMusicRemote_v001() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamMusicRemote_v001();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_RegisterSteamMusicRemote")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _RegisterSteamMusicRemote(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchName);
#else
		private static bool _RegisterSteamMusicRemote(IntPtr self, string pchName) => default;
#endif

		internal bool RegisterSteamMusicRemote([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchName)
		{
			return _RegisterSteamMusicRemote(Self, pchName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_DeregisterSteamMusicRemote")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _DeregisterSteamMusicRemote(IntPtr self);
#else
		private static bool _DeregisterSteamMusicRemote(IntPtr self) => default;
#endif

		internal bool DeregisterSteamMusicRemote()
		{
			return _DeregisterSteamMusicRemote(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_BIsCurrentMusicRemote")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsCurrentMusicRemote(IntPtr self);
#else
		private static bool _BIsCurrentMusicRemote(IntPtr self) => default;
#endif

		internal bool BIsCurrentMusicRemote()
		{
			return _BIsCurrentMusicRemote(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_BActivationSuccess")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BActivationSuccess(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _BActivationSuccess(IntPtr self, bool bValue) => default;
#endif

		internal bool BActivationSuccess([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _BActivationSuccess(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetDisplayName")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetDisplayName(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchDisplayName);
#else
		private static bool _SetDisplayName(IntPtr self, string pchDisplayName) => default;
#endif

		internal bool SetDisplayName([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchDisplayName)
		{
			return _SetDisplayName(Self, pchDisplayName);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetPNGIcon_64x64")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetPNGIcon_64x64(IntPtr self, IntPtr pvBuffer, uint cbBufferLength);
#else
		private static bool _SetPNGIcon_64x64(IntPtr self, IntPtr pvBuffer, uint cbBufferLength) => default;
#endif

		internal bool SetPNGIcon_64x64(IntPtr pvBuffer, uint cbBufferLength)
		{
			return _SetPNGIcon_64x64(Self, pvBuffer, cbBufferLength);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnablePlayPrevious")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnablePlayPrevious(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnablePlayPrevious(IntPtr self, bool bValue) => default;
#endif

		internal bool EnablePlayPrevious([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnablePlayPrevious(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnablePlayNext")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnablePlayNext(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnablePlayNext(IntPtr self, bool bValue) => default;
#endif

		internal bool EnablePlayNext([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnablePlayNext(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnableShuffled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnableShuffled(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnableShuffled(IntPtr self, bool bValue) => default;
#endif

		internal bool EnableShuffled([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnableShuffled(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnableLooped")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnableLooped(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnableLooped(IntPtr self, bool bValue) => default;
#endif

		internal bool EnableLooped([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnableLooped(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnableQueue")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnableQueue(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnableQueue(IntPtr self, bool bValue) => default;
#endif

		internal bool EnableQueue([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnableQueue(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_EnablePlaylists")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _EnablePlaylists(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _EnablePlaylists(IntPtr self, bool bValue) => default;
#endif

		internal bool EnablePlaylists([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _EnablePlaylists(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdatePlaybackStatus")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdatePlaybackStatus(IntPtr self, MusicStatus nStatus);
#else
		private static bool _UpdatePlaybackStatus(IntPtr self, MusicStatus nStatus) => default;
#endif

		internal bool UpdatePlaybackStatus(MusicStatus nStatus)
		{
			return _UpdatePlaybackStatus(Self, nStatus);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateShuffled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateShuffled(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _UpdateShuffled(IntPtr self, bool bValue) => default;
#endif

		internal bool UpdateShuffled([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _UpdateShuffled(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateLooped")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateLooped(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bValue);
#else
		private static bool _UpdateLooped(IntPtr self, bool bValue) => default;
#endif

		internal bool UpdateLooped([MarshalAs(UnmanagedType.U1)] bool bValue)
		{
			return _UpdateLooped(Self, bValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateVolume")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateVolume(IntPtr self, float flValue);
#else
		private static bool _UpdateVolume(IntPtr self, float flValue) => default;
#endif

		internal bool UpdateVolume(float flValue)
		{
			return _UpdateVolume(Self, flValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_CurrentEntryWillChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CurrentEntryWillChange(IntPtr self);
#else
		private static bool _CurrentEntryWillChange(IntPtr self) => default;
#endif

		internal bool CurrentEntryWillChange()
		{
			return _CurrentEntryWillChange(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_CurrentEntryIsAvailable")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CurrentEntryIsAvailable(IntPtr self, [MarshalAs(UnmanagedType.U1)] bool bAvailable);
#else
		private static bool _CurrentEntryIsAvailable(IntPtr self, bool bAvailable) => default;
#endif

		internal bool CurrentEntryIsAvailable([MarshalAs(UnmanagedType.U1)] bool bAvailable)
		{
			return _CurrentEntryIsAvailable(Self, bAvailable);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateCurrentEntryText")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateCurrentEntryText(IntPtr self, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchText);
#else
		private static bool _UpdateCurrentEntryText(IntPtr self, string pchText) => default;
#endif

		internal bool UpdateCurrentEntryText([MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchText)
		{
			return _UpdateCurrentEntryText(Self, pchText);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateCurrentEntryElapsedSeconds(IntPtr self, int nValue);
#else
		private static bool _UpdateCurrentEntryElapsedSeconds(IntPtr self, int nValue) => default;
#endif

		internal bool UpdateCurrentEntryElapsedSeconds(int nValue)
		{
			return _UpdateCurrentEntryElapsedSeconds(Self, nValue);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_UpdateCurrentEntryCoverArt")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _UpdateCurrentEntryCoverArt(IntPtr self, IntPtr pvBuffer, uint cbBufferLength);
#else
		private static bool _UpdateCurrentEntryCoverArt(IntPtr self, IntPtr pvBuffer, uint cbBufferLength) => default;
#endif

		internal bool UpdateCurrentEntryCoverArt(IntPtr pvBuffer, uint cbBufferLength)
		{
			return _UpdateCurrentEntryCoverArt(Self, pvBuffer, cbBufferLength);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_CurrentEntryDidChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _CurrentEntryDidChange(IntPtr self);
#else
		private static bool _CurrentEntryDidChange(IntPtr self) => default;
#endif

		internal bool CurrentEntryDidChange()
		{
			return _CurrentEntryDidChange(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_QueueWillChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _QueueWillChange(IntPtr self);
#else
		private static bool _QueueWillChange(IntPtr self) => default;
#endif

		internal bool QueueWillChange()
		{
			return _QueueWillChange(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_ResetQueueEntries")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ResetQueueEntries(IntPtr self);
#else
		private static bool _ResetQueueEntries(IntPtr self) => default;
#endif

		internal bool ResetQueueEntries()
		{
			return _ResetQueueEntries(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetQueueEntry")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetQueueEntry(IntPtr self, int nID, int nPosition, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchEntryText);
#else
		private static bool _SetQueueEntry(IntPtr self, int nID, int nPosition, string pchEntryText) => default;
#endif

		internal bool SetQueueEntry(int nID, int nPosition, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchEntryText)
		{
			return _SetQueueEntry(Self, nID, nPosition, pchEntryText);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetCurrentQueueEntry")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetCurrentQueueEntry(IntPtr self, int nID);
#else
		private static bool _SetCurrentQueueEntry(IntPtr self, int nID) => default;
#endif

		internal bool SetCurrentQueueEntry(int nID)
		{
			return _SetCurrentQueueEntry(Self, nID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_QueueDidChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _QueueDidChange(IntPtr self);
#else
		private static bool _QueueDidChange(IntPtr self) => default;
#endif

		internal bool QueueDidChange()
		{
			return _QueueDidChange(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_PlaylistWillChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _PlaylistWillChange(IntPtr self);
#else
		private static bool _PlaylistWillChange(IntPtr self) => default;
#endif

		internal bool PlaylistWillChange()
		{
			return _PlaylistWillChange(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_ResetPlaylistEntries")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _ResetPlaylistEntries(IntPtr self);
#else
		private static bool _ResetPlaylistEntries(IntPtr self) => default;
#endif

		internal bool ResetPlaylistEntries()
		{
			return _ResetPlaylistEntries(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetPlaylistEntry")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetPlaylistEntry(IntPtr self, int nID, int nPosition, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchEntryText);
#else
		private static bool _SetPlaylistEntry(IntPtr self, int nID, int nPosition, string pchEntryText) => default;
#endif

		internal bool SetPlaylistEntry(int nID, int nPosition, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string pchEntryText)
		{
			return _SetPlaylistEntry(Self, nID, nPosition, pchEntryText);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_SetCurrentPlaylistEntry")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _SetCurrentPlaylistEntry(IntPtr self, int nID);
#else
		private static bool _SetCurrentPlaylistEntry(IntPtr self, int nID) => default;
#endif

		internal bool SetCurrentPlaylistEntry(int nID)
		{
			return _SetCurrentPlaylistEntry(Self, nID);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusicRemote_PlaylistDidChange")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _PlaylistDidChange(IntPtr self);
#else
		private static bool _PlaylistDidChange(IntPtr self) => default;
#endif

		internal bool PlaylistDidChange()
		{
			return _PlaylistDidChange(Self);
		}
	}
}

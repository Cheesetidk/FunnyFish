using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	internal class ISteamMusic : SteamInterface
	{
		internal ISteamMusic(bool IsGameServer)
		{
			SetupInterface(IsGameServer);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
		internal static extern IntPtr SteamAPI_SteamMusic_v001();
#else
		internal static IntPtr SteamAPI_SteamMusic_v001() => default;
#endif

		public override IntPtr GetUserInterfacePointer()
		{
			return SteamAPI_SteamMusic_v001();
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_BIsEnabled")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsEnabled(IntPtr self);
#else
		private static bool _BIsEnabled(IntPtr self) => default;
#endif

		internal bool BIsEnabled()
		{
			return _BIsEnabled(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_BIsPlaying")]
		[return: MarshalAs(UnmanagedType.I1)]
		private static extern bool _BIsPlaying(IntPtr self);
#else
		private static bool _BIsPlaying(IntPtr self) => default;
#endif

		internal bool BIsPlaying()
		{
			return _BIsPlaying(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_GetPlaybackStatus")]
		private static extern MusicStatus _GetPlaybackStatus(IntPtr self);
#else
		private static MusicStatus _GetPlaybackStatus(IntPtr self) => default;
#endif

		internal MusicStatus GetPlaybackStatus()
		{
			return _GetPlaybackStatus(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_Play")]
		private static extern void _Play(IntPtr self);
#else
		private static void _Play(IntPtr self) { }
#endif

		internal void Play()
		{
			_Play(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_Pause")]
		private static extern void _Pause(IntPtr self);
#else
		private static void _Pause(IntPtr self) { }
#endif

		internal void Pause()
		{
			_Pause(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_PlayPrevious")]
		private static extern void _PlayPrevious(IntPtr self);
#else
		private static void _PlayPrevious(IntPtr self) { }
#endif

		internal void PlayPrevious()
		{
			_PlayPrevious(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_PlayNext")]
		private static extern void _PlayNext(IntPtr self);
#else
		private static void _PlayNext(IntPtr self) { }
#endif

		internal void PlayNext()
		{
			_PlayNext(Self);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_SetVolume")]
		private static extern void _SetVolume(IntPtr self, float flVolume);
#else
		private static void _SetVolume(IntPtr self, float flVolume) { }
#endif

		internal void SetVolume(float flVolume)
		{
			_SetVolume(Self, flVolume);
		}

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_ISteamMusic_GetVolume")]
		private static extern float _GetVolume(IntPtr self);
#else
		private static float _GetVolume(IntPtr self) => default;
#endif

		internal float GetVolume()
		{
			return _GetVolume(Self);
		}
	}
}

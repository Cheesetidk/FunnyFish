using System.Runtime.InteropServices;
using Steamworks.Data;

namespace Steamworks
{
	internal static class SteamGameServer
	{
		internal static class Native
		{
#if !UNITY_WEBGL
			[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
			public static extern void SteamGameServer_RunCallbacks();
#else
			public static void SteamGameServer_RunCallbacks() { }
#endif

#if !UNITY_WEBGL
			[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
			public static extern void SteamGameServer_Shutdown();
#else
			public static void SteamGameServer_Shutdown() { }
#endif

#if !UNITY_WEBGL
			[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl)]
			public static extern HSteamPipe SteamGameServer_GetHSteamPipe();
#else
			public static HSteamPipe SteamGameServer_GetHSteamPipe() => default;
#endif
		}

		internal static void RunCallbacks()
		{
			Native.SteamGameServer_RunCallbacks();
		}

		internal static void Shutdown()
		{
			Native.SteamGameServer_Shutdown();
		}

		internal static HSteamPipe GetHSteamPipe()
		{
			return Native.SteamGameServer_GetHSteamPipe();
		}
	}
}

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Steamworks.Data
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct SteamDatagramHostedAddress
	{
		internal int CbSize;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		internal byte[] Data;

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamDatagramHostedAddress_Clear")]
		internal static extern void InternalClear(ref SteamDatagramHostedAddress self);
#else
		internal static void InternalClear(ref SteamDatagramHostedAddress self) { }
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamDatagramHostedAddress_GetPopID")]
		internal static extern SteamNetworkingPOPID InternalGetPopID(ref SteamDatagramHostedAddress self);
#else
		internal static SteamNetworkingPOPID InternalGetPopID(ref SteamDatagramHostedAddress self) => default;
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamDatagramHostedAddress_SetDevAddress")]
		internal static extern void InternalSetDevAddress(ref SteamDatagramHostedAddress self, uint nIP, ushort nPort, SteamNetworkingPOPID popid);
#else
		internal static void InternalSetDevAddress(ref SteamDatagramHostedAddress self, uint nIP, ushort nPort, SteamNetworkingPOPID popid) { }
#endif

		internal string DataUTF8()
		{
			return Encoding.UTF8.GetString(Data, 0, Array.IndexOf(Data, (byte)0));
		}
	}
}

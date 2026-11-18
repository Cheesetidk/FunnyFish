using System;
using System.Runtime.InteropServices;

namespace Steamworks.Data
{
	[StructLayout(LayoutKind.Explicit, Pack = 8)]
	internal struct NetKeyValue
	{
		[FieldOffset(0)]
		internal NetConfig Value;

		[FieldOffset(4)]
		internal NetConfigType DataType;

		[FieldOffset(8)]
		internal long Int64Value;

		[FieldOffset(8)]
		internal int Int32Value;

		[FieldOffset(8)]
		internal float FloatValue;

		[FieldOffset(8)]
		internal IntPtr PointerValue;

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingConfigValue_t_SetInt32")]
		internal static extern void InternalSetInt32(ref NetKeyValue self, NetConfig eVal, int data);
#else
		internal static void InternalSetInt32(ref NetKeyValue self, NetConfig eVal, int data) { }
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingConfigValue_t_SetInt64")]
		internal static extern void InternalSetInt64(ref NetKeyValue self, NetConfig eVal, long data);
#else
		internal static void InternalSetInt64(ref NetKeyValue self, NetConfig eVal, long data) { }
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingConfigValue_t_SetFloat")]
		internal static extern void InternalSetFloat(ref NetKeyValue self, NetConfig eVal, float data);
#else
		internal static void InternalSetFloat(ref NetKeyValue self, NetConfig eVal, float data) { }
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingConfigValue_t_SetPtr")]
		internal static extern void InternalSetPtr(ref NetKeyValue self, NetConfig eVal, IntPtr data);
#else
		internal static void InternalSetPtr(ref NetKeyValue self, NetConfig eVal, IntPtr data) { }
#endif

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingConfigValue_t_SetString")]
		internal static extern void InternalSetString(ref NetKeyValue self, NetConfig eVal, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalType = "Steamworks.Utf8StringToNative")] string data);
#else
		internal static void InternalSetString(ref NetKeyValue self, NetConfig eVal, string data) { }
#endif
	}
}

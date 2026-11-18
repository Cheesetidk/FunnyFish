using System;
using System.Runtime.InteropServices;

namespace Steamworks.Data
{
	internal struct NetMsg
	{
		internal IntPtr DataPtr;

		internal int DataSize;

		internal Connection Connection;

		internal NetIdentity Identity;

		internal long ConnectionUserData;

		internal long RecvTime;

		internal long MessageNumber;

		internal IntPtr FreeDataPtr;

		internal IntPtr ReleasePtr;

		internal int Channel;

		internal SendType Flags;

		internal long UserData;

		internal ushort IdxLane;

		internal ushort _pad1__;

#if !UNITY_WEBGL
		[DllImport("steam_api64", CallingConvention = CallingConvention.Cdecl, EntryPoint = "SteamAPI_SteamNetworkingMessage_t_Release")]
		internal unsafe static extern void InternalRelease(NetMsg* self);
#else
		internal unsafe static void InternalRelease(NetMsg* self) { }
#endif
	}
}

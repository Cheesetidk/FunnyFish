#if !UNITY_WEBGL
using System;
using UnityEngine;

namespace PrivateAPIBridge
{
	public static class PingExtensions
	{
		public static IntPtr GetPtr(this Ping @this)
		{
			return IntPtr.Zero;
		}
	}
}
#endif

using System;
using UnityEngine;

namespace PrivateAPIBridge
{
	public static class ObjectExtensions
	{
		public static IntPtr GetCachedPtr(this UnityEngine.Object @this)
		{
			return IntPtr.Zero;
		}

		public static bool CurrentThreadIsMainThread()
		{
			return true;
		}

		public static int GetOffsetOfInstanceIDInCPlusPlusObject()
		{
			return 0;
		}
	}
}

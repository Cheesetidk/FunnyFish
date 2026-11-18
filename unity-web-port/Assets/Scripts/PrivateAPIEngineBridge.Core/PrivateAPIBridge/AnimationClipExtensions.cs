using UnityEngine;

namespace PrivateAPIBridge
{
	public static class AnimationClipExtensions
	{
		public static float get_startTime(AnimationClip @this)
		{
			return 0f;
		}

		public static float get_stopTime(AnimationClip @this)
		{
			return @this != null ? @this.length : 0f;
		}

		public static bool get_hasRootMotion(AnimationClip @this)
		{
			return false;
		}
	}
}

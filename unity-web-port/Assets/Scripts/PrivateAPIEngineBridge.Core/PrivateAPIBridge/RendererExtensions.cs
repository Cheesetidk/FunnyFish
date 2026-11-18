using UnityEngine;

namespace PrivateAPIBridge
{
	public static class RendererExtensions
	{
		public static int GetMaterialCount(this Renderer @this)
		{
			return @this != null ? @this.sharedMaterials.Length : 0;
		}
	}
}

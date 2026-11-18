using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace PrivateAPIBridge
{
	public static class CommandBufferExtensions
	{
		public static IntPtr GetPtr(this CommandBuffer @this)
		{
			return IntPtr.Zero;
		}

		public static void Internal_DrawRenderer(this CommandBuffer @this, Renderer renderer, Material material, int submeshIndex, int shaderPass)
		{
			@this?.DrawRenderer(renderer, material, submeshIndex, shaderPass);
		}

		public static void Internal_DrawMesh(this CommandBuffer @this, Mesh mesh, Matrix4x4 matrix, Material material, int submeshIndex, int shaderPass, MaterialPropertyBlock properties)
		{
			@this?.DrawMesh(mesh, matrix, material, submeshIndex, shaderPass, properties);
		}
	}
}

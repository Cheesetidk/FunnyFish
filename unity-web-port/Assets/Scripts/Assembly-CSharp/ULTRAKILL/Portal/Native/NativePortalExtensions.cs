using System;
using System.Runtime.CompilerServices;
using ULTRAKILL.Portal.Geometry;
using Unity.Burst;
using Unity.Mathematics;

namespace ULTRAKILL.Portal.Native
{
	[BurstCompile]
	public static class NativePortalExtensions
	{
		internal static class CalculateData_00002B22_0024BurstDirectCall
		{
			public static void Initialize()
			{
			}

			public unsafe static void Invoke(ref NativePortal enter, ref NativePortal exit, in PortalHandle enterHandle, in PortalHandle exitHandle, in PlaneShape plane, in float3 enterPos, in quaternion enterRot, in float3 exitPos, in quaternion exitRot)
			{
				CalculateData_0024BurstManaged(ref enter, ref exit, in enterHandle, in exitHandle, in plane, in enterPos, in enterRot, in exitPos, in exitRot);
			}
		}

		internal static class Raycast_00002B23_0024BurstDirectCall
		{
			public static void Initialize()
			{
			}

			public unsafe static bool Invoke(in NativePortal portal, in PortalRay ray, out NativePortalIntersection intersection, bool allowBackfaces = false)
			{
				return portal.Raycast_0024BurstManaged(in ray, out intersection, allowBackfaces);
			}
		}

		[BurstCompile]
		public static void CalculateData(ref NativePortal enter, ref NativePortal exit, in PortalHandle enterHandle, in PortalHandle exitHandle, in PlaneShape plane, in float3 enterPos, in quaternion enterRot, in float3 exitPos, in quaternion exitRot)
		{
			CalculateData_00002B22_0024BurstDirectCall.Invoke(ref enter, ref exit, in enterHandle, in exitHandle, in plane, in enterPos, in enterRot, in exitPos, in exitRot);
		}

		[BurstCompile]
		public static bool Raycast(this in NativePortal portal, in PortalRay ray, out NativePortalIntersection intersection, bool allowBackfaces = false)
		{
			return Raycast_00002B23_0024BurstDirectCall.Invoke(in portal, in ray, out intersection, allowBackfaces);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile]
		internal static void CalculateData_0024BurstManaged(ref NativePortal enter, ref NativePortal exit, in PortalHandle enterHandle, in PortalHandle exitHandle, in PlaneShape plane, in float3 enterPos, in quaternion enterRot, in float3 exitPos, in quaternion exitRot)
		{
			float2 float5 = new float2(plane.width, plane.height);
			float2 dim = float5 * 0.5f;
			float4x4 float4x5 = float4x4.TRS(enterPos, enterRot, 1f);
			float4x4 float4x6 = math.fastinverse(float4x5);
			enter.handle = enterHandle;
			enter.valid = true;
			enter.dimensions = float5;
			enter.transform = new NativePortalTransform
			{
				toWorld = float4x5,
				toLocal = float4x6
			};
			enter.vertices = new PortalVertices(float4x5, dim);
			enter.plane = new MathPlane(float4x5.c2.xyz, float4x5.c3.xyz);
			float4x4 float4x7 = float4x4.TRS(exitPos, exitRot, 1f);
			float4x4 float4x8 = math.fastinverse(float4x7);
			exit.handle = exitHandle;
			exit.valid = true;
			exit.dimensions = float5;
			exit.transform = new NativePortalTransform
			{
				toWorld = float4x7,
				toLocal = float4x8
			};
			exit.vertices = new PortalVertices(float4x7, dim);
			exit.plane = new MathPlane(float4x7.c2.xyz, float4x7.c3.xyz);
			float4x4 a = math.mul(float4x7, NativePortal.ScaleMatrix);
			float4x4 a2 = math.mul(float4x5, NativePortal.ScaleMatrix);
			enter.travelMatrix = math.mul(a, float4x6);
			exit.travelMatrix = math.mul(a2, float4x8);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[BurstCompile]
		internal static bool Raycast_0024BurstManaged(this in NativePortal portal, in PortalRay ray, out NativePortalIntersection intersection, bool allowBackfaces = false)
		{
			intersection = default(NativePortalIntersection);
			intersection.handle = portal.handle;
			return PortalMath.Raycast(in ray, in portal.transform.toWorld, in portal.dimensions, out intersection.point, out intersection.distance, allowBackfaces);
		}
	}
}

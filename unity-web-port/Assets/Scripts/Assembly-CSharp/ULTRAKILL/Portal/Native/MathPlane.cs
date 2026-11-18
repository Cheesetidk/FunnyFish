using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Unity.Mathematics;

namespace ULTRAKILL.Portal.Native
{
	[Serializable]
	[DebuggerDisplay("{Normal}, {Distance}")]
	public struct MathPlane
	{
		public float4 NormalAndDistance;

		public float3 Normal
		{
			get => NormalAndDistance.xyz;
			set => NormalAndDistance.xyz = value;
		}

		public float Distance
		{
			get => NormalAndDistance.w;
			set => NormalAndDistance.w = value;
		}

		public MathPlane Flipped => new MathPlane { NormalAndDistance = -NormalAndDistance };

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public MathPlane(float coefficientA, float coefficientB, float coefficientC, float coefficientD)
		{
			NormalAndDistance = Normalize(new float4(coefficientA, coefficientB, coefficientC, coefficientD));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public MathPlane(float3 normal, float distance)
		{
			NormalAndDistance = Normalize(new float4(normal, distance));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public MathPlane(float3 normal, float3 pointInPlane)
			: this(normal, 0f - math.dot(normal, pointInPlane))
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public MathPlane(float3 vector1InPlane, float3 vector2InPlane, float3 pointInPlane)
			: this(math.cross(vector1InPlane, vector2InPlane), pointInPlane)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MathPlane CreateFromUnitNormalAndDistance(float3 unitNormal, float distance)
		{
			return new MathPlane { NormalAndDistance = new float4(unitNormal, distance) };
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MathPlane CreateFromUnitNormalAndPointInPlane(float3 unitNormal, float3 pointInPlane)
		{
			return new MathPlane { NormalAndDistance = new float4(unitNormal, 0f - math.dot(unitNormal, pointInPlane)) };
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MathPlane Normalize(MathPlane plane)
		{
			return new MathPlane { NormalAndDistance = Normalize(plane.NormalAndDistance) };
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float4 Normalize(float4 planeCoefficients)
		{
			float num = math.rsqrt(math.lengthsq(planeCoefficients.xyz));
			return planeCoefficients * num;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float SignedDistanceToPoint(float3 point)
		{
			return math.dot(NormalAndDistance, new float4(point, 1f));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public float3 Projection(float3 point)
		{
			return point - Normal * SignedDistanceToPoint(point);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator float4(MathPlane plane)
		{
			return plane.NormalAndDistance;
		}
	}
}

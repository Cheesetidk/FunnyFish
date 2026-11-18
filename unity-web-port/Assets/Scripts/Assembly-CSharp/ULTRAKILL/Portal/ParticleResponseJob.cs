using System;
using ULTRAKILL.Portal.Native;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.ParticleSystemJobs;

namespace ULTRAKILL.Portal
{
	[BurstCompile]
	public struct ParticleResponseJob : IJobParticleSystem
	{
		public float4x4 toLocal;

		public float4x4 toWorld;

		[ReadOnly]
		public NativePortalScene scene;

		[NativeDisableContainerSafetyRestriction]
		[ReadOnly]
		public NativeSlice<IntersectionAndIndex> intersections;

		[NativeDisableContainerSafetyRestriction]
		[ReadOnly]
		public NativeSlice<RaycastHit> hits;

		public void Execute(ParticleSystemJobData jobData)
		{
			ParticleSystemNativeArray4 customData = jobData.customData1;
			int count = jobData.count;
			for (int i = 0; i < count; i++)
			{
				NativePortalIntersection intersection = intersections[i].intersection;
				RaycastHit raycastHit = hits[i];
				bool flag = intersection.handle.IsValid();
				bool flag2 = raycastHit.colliderInstanceID != 0;
				if (!flag && !flag2)
				{
					continue;
				}
				if (flag && (!flag2 || intersection.distance < raycastHit.distance))
				{
					PortalHandle handle = intersection.handle;
					NativePortal nativePortal = scene.LookupPortal(in handle);
					if (nativePortal.valid)
					{
						float4x4 travelMatrix = nativePortal.travelMatrix;
						customData[i] = math.float4(math.transform(travelMatrix, intersection.point), 1f);
						ParticleSystemNativeArray3 positions = jobData.positions;
						ParticleSystemNativeArray3 velocities = jobData.velocities;
						Vector3 vector2 = positions[i];
						Vector3 vector3 = velocities[i];
						float3 b = math.transform(toWorld, vector2);
						b = math.transform(travelMatrix, b);
						float3 b2 = math.rotate(toWorld, vector3);
						b2 = math.rotate(travelMatrix, b2);
						positions[i] = math.transform(toLocal, b);
						velocities[i] = math.rotate(toLocal, b2);
					}
				}
				else
				{
					NativeArray<float> aliveTimePercent = jobData.aliveTimePercent;
					aliveTimePercent[i] = 100f;
				}
			}
		}
	}
}

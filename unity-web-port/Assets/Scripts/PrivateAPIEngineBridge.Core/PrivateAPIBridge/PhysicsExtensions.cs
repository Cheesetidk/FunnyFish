using System;
using UnityEngine;

namespace PrivateAPIBridge
{
	public static class PhysicsExtensions
	{
		public static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Array.Empty<RaycastHit>();
		}
	}
}

using UnityEngine;

namespace PrivateAPIBridge
{
	public static class PhysicsSceneExtensions
	{
		public static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return physicsScene.Raycast(ray.origin, ray.direction, out hit, maxDistance, layerMask, queryTriggerInteraction);
		}

		public static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return physicsScene.Raycast(ray.origin, ray.direction, raycastHits, maxDistance, mask, queryTriggerInteraction);
		}
	}
}

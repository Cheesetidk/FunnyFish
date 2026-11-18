using UnityEngine;
using UnityEngine.AI;

namespace PrivateAPIBridge
{
	public static class NavMeshExtensions
	{
		public static void GetSettingsByIndex_Injected(int index, out NavMeshBuildSettings ret)
		{
			ret = NavMesh.GetSettingsByIndex(index);
		}

		public static int AddLinkInternal_Injected(ref NavMeshLinkData link, ref Vector3 position, ref Quaternion rotation)
		{
			NavMesh.AddLink(link, position, rotation);
			return 0;
		}
	}
}

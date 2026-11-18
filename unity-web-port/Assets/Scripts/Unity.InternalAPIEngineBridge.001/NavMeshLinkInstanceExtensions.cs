using UnityEngine.AI;

public static class NavMeshLinkInstanceExtensions
{
	public static NavMeshLinkInstance Create(int id)
	{
		return new NavMeshLinkInstance
		{
			id = id
		};
	}

	public static void SetID(this ref NavMeshLinkInstance instance, int id)
	{
		instance.id = id;
	}
}

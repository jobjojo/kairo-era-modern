using UnityEngine.Scripting;

namespace UnityEngine.AI;

public static class NavMesh
{
	public delegate void OnNavMeshPreUpdate();

	public static OnNavMeshPreUpdate onPreUpdate;

	[RequiredByNativeCode]
	private static void Internal_CallOnNavMeshPreUpdate()
	{
	}
}

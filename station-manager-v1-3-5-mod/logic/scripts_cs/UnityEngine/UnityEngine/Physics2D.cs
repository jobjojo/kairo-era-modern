using System.Collections.Generic;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public class Physics2D
{
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D;

	public static bool queriesHitTriggers
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	[ExcludeFromDocs]
	[RequiredByNativeCode]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction)
	{
		return default;
	}

	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results)
	{
		return 0;
	}

	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance)
	{
		return 0;
	}

	private static void Internal_Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, out RaycastHit2D raycastHit)
	{
		raycastHit = default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_Raycast(ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D raycastHit)
	{
		raycastHit = default;
	}

	private static int Internal_RaycastNonAlloc(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_Internal_RaycastNonAlloc(ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, RaycastHit2D[] results)
	{
		return 0;
	}

	[RequiredByNativeCode]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static RaycastHit2D[] INTERNAL_CALL_GetRayIntersectionAll(ref Ray ray, float distance, int layerMask)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	internal static Rigidbody2D GetRigidbodyFromInstanceID(int instanceID)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	internal static Collider2D GetColliderFromInstanceID(int instanceID)
	{
		return null;
	}
}

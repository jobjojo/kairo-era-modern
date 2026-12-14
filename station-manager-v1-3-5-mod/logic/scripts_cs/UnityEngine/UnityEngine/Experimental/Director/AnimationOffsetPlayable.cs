using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Director;

[RequiredByNativeCode]
internal sealed class AnimationOffsetPlayable : AnimationPlayable
{
	public Vector3 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion rotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private static Vector3 GetPosition(ref PlayableHandle handle)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetPosition(ref PlayableHandle handle, out Vector3 value)
	{
		value = default;
	}

	private static void SetPosition(ref PlayableHandle handle, Vector3 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetPosition(ref PlayableHandle handle, ref Vector3 value)
	{
	}

	private static Quaternion GetRotation(ref PlayableHandle handle)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetRotation(ref PlayableHandle handle, out Quaternion value)
	{
		value = default;
	}

	private static void SetRotation(ref PlayableHandle handle, Quaternion value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetRotation(ref PlayableHandle handle, ref Quaternion value)
	{
	}
}

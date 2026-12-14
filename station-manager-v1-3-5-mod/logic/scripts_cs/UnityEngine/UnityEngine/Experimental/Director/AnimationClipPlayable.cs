using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Director;

[RequiredByNativeCode]
public sealed class AnimationClipPlayable : AnimationPlayable
{
	public AnimationClip clip => null;

	public float speed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool applyFootIK
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal bool removeStartOffset
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private static AnimationClip GetAnimationClip(ref PlayableHandle handle)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimationClip INTERNAL_CALL_GetAnimationClip(ref PlayableHandle handle)
	{
		return null;
	}

	private static float GetSpeed(ref PlayableHandle handle)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static float INTERNAL_CALL_GetSpeed(ref PlayableHandle handle)
	{
		return 0f;
	}

	private static void SetSpeed(ref PlayableHandle handle, float value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetSpeed(ref PlayableHandle handle, float value)
	{
	}

	private static bool GetApplyFootIK(ref PlayableHandle handle)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_GetApplyFootIK(ref PlayableHandle handle)
	{
		return false;
	}

	private static void SetApplyFootIK(ref PlayableHandle handle, bool value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetApplyFootIK(ref PlayableHandle handle, bool value)
	{
	}

	private static bool GetRemoveStartOffset(ref PlayableHandle handle)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_GetRemoveStartOffset(ref PlayableHandle handle)
	{
		return false;
	}

	private static void SetRemoveStartOffset(ref PlayableHandle handle, bool value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetRemoveStartOffset(ref PlayableHandle handle, bool value)
	{
	}
}

using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class CanvasGroup : Component, ICanvasRaycastFilter
{
	public float alpha
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0f;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool interactable
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool blocksRaycasts
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool ignoreParentGroups
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		return false;
	}
}

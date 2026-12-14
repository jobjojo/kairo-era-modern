using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class RectTransform : Transform
{
	public delegate void ReapplyDrivenProperties(RectTransform driven);

	public enum Edge
	{
		Left = 0,
		Right = 1,
		Top = 2,
		Bottom = 3
	}

	public enum Axis
	{
		Horizontal = 0,
		Vertical = 1
	}

	private static ReapplyDrivenProperties reapplyDrivenProperties__BackingField;

	public Rect rect => default;

	public Vector2 anchorMin
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 anchorMax
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 anchoredPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 sizeDelta
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 pivot
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 offsetMin
	{
		set
		{
		}
	}

	public Vector2 offsetMax
	{
		set
		{
		}
	}

	public static event ReapplyDrivenProperties reapplyDrivenProperties
	{
		add
		{
		}
		remove
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_rect(out Rect value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_anchorMin(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_anchorMin(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_anchorMax(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_anchorMax(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_anchoredPosition(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_anchoredPosition(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_sizeDelta(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_sizeDelta(ref Vector2 value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_get_pivot(out Vector2 value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	private void INTERNAL_set_pivot(ref Vector2 value)
	{
	}

	[RequiredByNativeCode]
	internal static void SendReapplyDrivenProperties(RectTransform driven)
	{
	}

	public void GetLocalCorners(Vector3[] fourCornersArray)
	{
	}

	public void GetWorldCorners(Vector3[] fourCornersArray)
	{
	}

	public void SetInsetAndSizeFromParentEdge(Edge edge, float inset, float size)
	{
	}

	public void SetSizeWithCurrentAnchors(Axis axis, float size)
	{
	}

	private Vector2 GetParentSize()
	{
		return default;
	}
}

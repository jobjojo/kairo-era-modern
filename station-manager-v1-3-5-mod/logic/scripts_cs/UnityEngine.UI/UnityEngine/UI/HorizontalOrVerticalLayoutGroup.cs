namespace UnityEngine.UI;

public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup
{
	[SerializeField]
	protected float m_Spacing;

	[SerializeField]
	protected bool m_ChildForceExpandWidth;

	[SerializeField]
	protected bool m_ChildForceExpandHeight;

	[SerializeField]
	protected bool m_ChildControlWidth;

	[SerializeField]
	protected bool m_ChildControlHeight;

	public float spacing
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool childForceExpandWidth
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool childForceExpandHeight
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool childControlWidth
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool childControlHeight
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected void CalcAlongAxis(int axis, bool isVertical)
	{
	}

	protected void SetChildrenAlongAxis(int axis, bool isVertical)
	{
	}

	private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible)
	{
		min = default;
		preferred = default;
		flexible = default;
	}
}

using System.Collections.Generic;

namespace UnityEngine;

internal class GUILayoutGroup : GUILayoutEntry
{
	public List<GUILayoutEntry> entries;

	public bool isVertical;

	public bool resetCoords;

	public float spacing;

	public bool sameSize;

	public bool isWindow;

	public int windowID;

	private int m_Cursor;

	protected int m_StretchableCountX;

	protected int m_StretchableCountY;

	protected bool m_UserSpecifiedWidth;

	protected bool m_UserSpecifiedHeight;

	protected float m_ChildMinWidth;

	protected float m_ChildMaxWidth;

	protected float m_ChildMinHeight;

	protected float m_ChildMaxHeight;

	private readonly RectOffset m_Margin;

	public override RectOffset margin => null;

	public GUILayoutGroup()
		: base(0f, 0f, 0f, 0f, null)
	{
	}

	public override void ApplyOptions(GUILayoutOption[] options)
	{
	}

	protected override void ApplyStyleSettings(GUIStyle style)
	{
	}

	public void ResetCursor()
	{
	}

	public override void CalcWidth()
	{
	}

	public override void SetHorizontal(float x, float width)
	{
	}

	public override void CalcHeight()
	{
	}

	public override void SetVertical(float y, float height)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

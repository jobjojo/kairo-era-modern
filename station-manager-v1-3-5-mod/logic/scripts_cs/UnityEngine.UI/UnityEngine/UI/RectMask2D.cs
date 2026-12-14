using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class RectMask2D : UIBehaviour, IClipper, ICanvasRaycastFilter
{
	[NonSerialized]
	private readonly RectangularVertexClipper m_VertexClipper;

	[NonSerialized]
	private RectTransform m_RectTransform;

	[NonSerialized]
	private HashSet<IClippable> m_ClipTargets;

	[NonSerialized]
	private bool m_ShouldRecalculateClipRects;

	[NonSerialized]
	private List<RectMask2D> m_Clippers;

	[NonSerialized]
	private Rect m_LastClipRectCanvasSpace;

	[NonSerialized]
	private bool m_LastValidClipRect;

	[NonSerialized]
	private bool m_ForceClip;

	public Rect canvasRect => default;

	public RectTransform rectTransform => null;

	protected RectMask2D()
	{
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}

	public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		return false;
	}

	public virtual void PerformClipping()
	{
	}

	public void AddClippable(IClippable clippable)
	{
	}

	public void RemoveClippable(IClippable clippable)
	{
	}

	protected override void OnTransformParentChanged()
	{
	}

	protected override void OnCanvasHierarchyChanged()
	{
	}
}

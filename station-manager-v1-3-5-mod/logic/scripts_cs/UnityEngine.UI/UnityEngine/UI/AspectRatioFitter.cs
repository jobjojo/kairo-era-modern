using System;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class AspectRatioFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	public enum AspectMode
	{
		None = 0,
		WidthControlsHeight = 1,
		HeightControlsWidth = 2,
		FitInParent = 3,
		EnvelopeParent = 4
	}

	[SerializeField]
	private AspectMode m_AspectMode;

	[SerializeField]
	private float m_AspectRatio;

	[NonSerialized]
	private RectTransform m_Rect;

	private DrivenRectTransformTracker m_Tracker;

	public AspectMode aspectMode
	{
		get
		{
			return AspectMode.None;
		}
		set
		{
		}
	}

	public float aspectRatio
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private RectTransform rectTransform => null;

	protected AspectRatioFitter()
	{
	}

	protected override void OnEnable()
	{
	}

	protected override void OnDisable()
	{
	}

	protected override void OnRectTransformDimensionsChange()
	{
	}

	private void UpdateRect()
	{
	}

	private float GetSizeDeltaToProduceSize(float size, int axis)
	{
		return 0f;
	}

	private Vector2 GetParentSize()
	{
		return default;
	}

	public virtual void SetLayoutHorizontal()
	{
	}

	public virtual void SetLayoutVertical()
	{
	}

	protected void SetDirty()
	{
	}
}

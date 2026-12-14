using System.Collections.Generic;

namespace UnityEngine.EventSystems;

public class PhysicsRaycaster : BaseRaycaster
{
	protected const int kNoEventMaskSet = -1;

	protected Camera m_EventCamera;

	[SerializeField]
	protected LayerMask m_EventMask;

	public override Camera eventCamera => null;

	public virtual int depth => 0;

	public int finalEventMask => 0;

	public LayerMask eventMask
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	protected PhysicsRaycaster()
	{
	}

	protected void ComputeRayAndDistance(PointerEventData eventData, out Ray ray, out float distanceToClipPlane)
	{
		ray = default;
		distanceToClipPlane = default;
	}

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
	{
	}
}

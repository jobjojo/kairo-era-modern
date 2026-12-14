using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public struct RaycastHit
{
	private Vector3 m_Point;

	private Vector3 m_Normal;

	private int m_FaceID;

	private float m_Distance;

	private Vector2 m_UV;

	private Collider m_Collider;

	public Vector3 point => default;

	public Vector3 normal => default;

	public float distance => 0f;

	public Collider collider => null;
}

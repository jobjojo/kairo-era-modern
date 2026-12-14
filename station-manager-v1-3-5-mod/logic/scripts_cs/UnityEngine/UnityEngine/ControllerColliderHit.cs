using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class ControllerColliderHit
{
	internal CharacterController m_Controller;

	internal Collider m_Collider;

	internal Vector3 m_Point;

	internal Vector3 m_Normal;

	internal Vector3 m_MoveDirection;

	internal float m_MoveLength;

	internal int m_Push;

	public CharacterController controller => null;

	public Collider collider => null;

	public Rigidbody rigidbody => null;

	public GameObject gameObject => null;

	public Transform transform => null;

	public Vector3 point => default;

	public Vector3 normal => default;

	public Vector3 moveDirection => default;

	public float moveLength => 0f;

	private bool push
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}

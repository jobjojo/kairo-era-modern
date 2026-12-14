using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class Collision2D
{
	internal int m_Collider;

	internal int m_OtherCollider;

	internal int m_Rigidbody;

	internal int m_OtherRigidbody;

	internal ContactPoint2D[] m_Contacts;

	internal Vector2 m_RelativeVelocity;

	internal int m_Enabled;

	public Collider2D collider => null;

	public Collider2D otherCollider => null;

	public Rigidbody2D rigidbody => null;

	public Rigidbody2D otherRigidbody => null;

	public Transform transform => null;

	public GameObject gameObject => null;

	public ContactPoint2D[] contacts => null;

	public Vector2 relativeVelocity => default;

	public bool enabled => false;
}

using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class Collision
{
	internal Vector3 m_Impulse;

	internal Vector3 m_RelativeVelocity;

	internal Rigidbody m_Rigidbody;

	internal Collider m_Collider;

	internal ContactPoint[] m_Contacts;

	public Vector3 relativeVelocity => default;

	public Rigidbody rigidbody => null;

	public Collider collider => null;

	public Transform transform => null;

	public GameObject gameObject => null;

	public ContactPoint[] contacts => null;

	public Vector3 impulse => default;

	[Obsolete]
	public Vector3 impactForceSum => default;

	[Obsolete]
	public Vector3 frictionForceSum => default;

	[Obsolete]
	public Component other => null;

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}
}

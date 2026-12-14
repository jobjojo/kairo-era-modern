using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 56)]
[UsedByNativeCode]
public struct ContactPoint2D
{
	internal Vector2 m_Point;

	internal Vector2 m_Normal;

	internal Vector2 m_RelativeVelocity;

	internal float m_Separation;

	internal float m_NormalImpulse;

	internal float m_TangentImpulse;

	internal int m_Collider;

	internal int m_OtherCollider;

	internal int m_Rigidbody;

	internal int m_OtherRigidbody;

	internal int m_Enabled;
}

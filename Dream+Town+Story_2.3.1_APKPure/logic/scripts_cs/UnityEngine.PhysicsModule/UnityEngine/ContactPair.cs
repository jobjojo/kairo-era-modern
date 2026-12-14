using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public readonly struct ContactPair
{
	internal readonly int m_ColliderID;

	internal readonly int m_OtherColliderID;

	internal readonly IntPtr m_StartPtr;

	internal readonly uint m_NbPoints;

	internal readonly CollisionPairFlags m_Flags;

	internal readonly CollisionPairEventFlags m_Events;

	internal readonly Vector3 m_ImpulseSum;
}

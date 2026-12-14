using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[UsedByNativeCode]
public struct Plane(Vector3 inNormal, Vector3 inPoint)
{
	private Vector3 m_Normal = default;

	private float m_Distance = 0f;

	public Vector3 normal => default;

	public float distance => 0f;

	public bool Raycast(Ray ray, out float enter)
	{
		enter = default;
		return false;
	}
}

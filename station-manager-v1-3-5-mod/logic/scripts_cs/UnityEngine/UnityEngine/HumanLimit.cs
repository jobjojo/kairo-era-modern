using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 44)]
public struct HumanLimit
{
	private Vector3 m_Min;

	private Vector3 m_Max;

	private Vector3 m_Center;

	private float m_AxisLength;

	private int m_UseDefaultValues;
}

using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 8)]
public struct CullingGroupEvent
{
	private int m_Index;

	private byte m_PrevState;

	private byte m_ThisState;
}

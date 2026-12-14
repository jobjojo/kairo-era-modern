using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 4)]
[UsedByNativeCode]
public struct LayerMask
{
	private int m_Mask;

	public int value => 0;

	public static implicit operator int(LayerMask mask)
	{
		return 0;
	}

	public static implicit operator LayerMask(int intVal)
	{
		return default;
	}
}

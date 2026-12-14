using System.Runtime.InteropServices;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 8)]
public struct RangeInt
{
	public int start;

	public int length;

	public int end => 0;
}

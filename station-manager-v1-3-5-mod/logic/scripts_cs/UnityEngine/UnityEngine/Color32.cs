using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 4)]
[UsedByNativeCode]
[IL2CPPStructAlignment]
public struct Color32(byte r, byte g, byte b, byte a)
{
	public byte r = 0;

	public byte g = 0;

	public byte b = 0;

	public byte a = 0;

	public static implicit operator Color32(Color c)
	{
		return default;
	}

	public static implicit operator Color(Color32 c)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}

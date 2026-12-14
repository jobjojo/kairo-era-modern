using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[UsedByNativeCode]
public struct Color
{
	public float r = 0f;

	public float g = 0f;

	public float b = 0f;

	public float a = 0f;

	public static Color red => default;

	public static Color white => default;

	public static Color black => default;

	public static Color clear => default;

	public Color(float r, float g, float b, float a)
	{
	}

	public Color(float r, float g, float b)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static Color operator *(Color a, float b)
	{
		return default;
	}

	public static Color operator *(float b, Color a)
	{
		return default;
	}

	public static bool operator ==(Color lhs, Color rhs)
	{
		return false;
	}

	public static bool operator !=(Color lhs, Color rhs)
	{
		return false;
	}

	public static Color Lerp(Color a, Color b, float t)
	{
		return default;
	}

	public static implicit operator Vector4(Color c)
	{
		return default;
	}
}

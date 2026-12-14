using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[UsedByNativeCode]
public struct Vector4(float x, float y, float z, float w)
{
	public const float kEpsilon = 1E-05f;

	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	public float w = 0f;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public float sqrMagnitude => 0f;

	public static Vector4 zero => default;

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static float Dot(Vector4 a, Vector4 b)
	{
		return 0f;
	}

	public static Vector4 operator -(Vector4 a, Vector4 b)
	{
		return default;
	}

	public static Vector4 operator *(Vector4 a, float d)
	{
		return default;
	}

	public static Vector4 operator /(Vector4 a, float d)
	{
		return default;
	}

	public static bool operator ==(Vector4 lhs, Vector4 rhs)
	{
		return false;
	}

	public static implicit operator Vector4(Vector3 v)
	{
		return default;
	}

	public static implicit operator Vector4(Vector2 v)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public static float SqrMagnitude(Vector4 a)
	{
		return 0f;
	}
}

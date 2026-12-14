using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 8)]
[UsedByNativeCode]
public struct Vector2(float x, float y)
{
	public float x = 0f;

	public float y = 0f;

	public const float kEpsilon = 1E-05f;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public float magnitude => 0f;

	public float sqrMagnitude => 0f;

	public static Vector2 zero => default;

	public static Vector2 one => default;

	public static Vector2 up => default;

	public static Vector2 right => default;

	public void Set(float newX, float newY)
	{
	}

	public static Vector2 Scale(Vector2 a, Vector2 b)
	{
		return default;
	}

	public void Normalize()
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

	public static float Dot(Vector2 lhs, Vector2 rhs)
	{
		return 0f;
	}

	public static Vector2 operator +(Vector2 a, Vector2 b)
	{
		return default;
	}

	public static Vector2 operator -(Vector2 a, Vector2 b)
	{
		return default;
	}

	public static Vector2 operator -(Vector2 a)
	{
		return default;
	}

	public static Vector2 operator *(Vector2 a, float d)
	{
		return default;
	}

	public static Vector2 operator /(Vector2 a, float d)
	{
		return default;
	}

	public static bool operator ==(Vector2 lhs, Vector2 rhs)
	{
		return false;
	}

	public static bool operator !=(Vector2 lhs, Vector2 rhs)
	{
		return false;
	}

	public static implicit operator Vector2(Vector3 v)
	{
		return default;
	}

	public static implicit operator Vector3(Vector2 v)
	{
		return default;
	}
}

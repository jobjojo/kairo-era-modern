using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 12)]
[UsedByNativeCode]
public struct Vector3
{
	public const float kEpsilon = 1E-05f;

	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public Vector3 normalized => default;

	public float magnitude => 0f;

	public float sqrMagnitude => 0f;

	public static Vector3 zero => default;

	public static Vector3 one => default;

	public static Vector3 forward => default;

	public static Vector3 back => default;

	public static Vector3 up => default;

	public static Vector3 down => default;

	public static Vector3 left => default;

	public static Vector3 right => default;

	public Vector3(float x, float y, float z)
	{
	}

	public Vector3(float x, float y)
	{
	}

	[ThreadAndSerializationSafe]
	public static Vector3 Slerp(Vector3 a, Vector3 b, float t)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Slerp(ref Vector3 a, ref Vector3 b, float t, out Vector3 value)
	{
		value = default;
	}

	public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
	{
		return default;
	}

	public void Set(float new_x, float new_y, float new_z)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static Vector3 Normalize(Vector3 value)
	{
		return default;
	}

	public void Normalize()
	{
	}

	public static float Dot(Vector3 lhs, Vector3 rhs)
	{
		return 0f;
	}

	public static float Angle(Vector3 from, Vector3 to)
	{
		return 0f;
	}

	public static float Distance(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	public static float Magnitude(Vector3 a)
	{
		return 0f;
	}

	public static float SqrMagnitude(Vector3 a)
	{
		return 0f;
	}

	public static Vector3 Min(Vector3 lhs, Vector3 rhs)
	{
		return default;
	}

	public static Vector3 Max(Vector3 lhs, Vector3 rhs)
	{
		return default;
	}

	public static Vector3 operator +(Vector3 a, Vector3 b)
	{
		return default;
	}

	public static Vector3 operator -(Vector3 a, Vector3 b)
	{
		return default;
	}

	public static Vector3 operator *(Vector3 a, float d)
	{
		return default;
	}

	public static Vector3 operator *(float d, Vector3 a)
	{
		return default;
	}

	public static Vector3 operator /(Vector3 a, float d)
	{
		return default;
	}

	public static bool operator ==(Vector3 lhs, Vector3 rhs)
	{
		return false;
	}

	public static bool operator !=(Vector3 lhs, Vector3 rhs)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

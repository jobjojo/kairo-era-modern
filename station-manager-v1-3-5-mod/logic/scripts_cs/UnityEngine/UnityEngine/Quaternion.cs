using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 16)]
[UsedByNativeCode]
public struct Quaternion(float x, float y, float z, float w)
{
	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	public float w = 0f;

	public static Quaternion identity => default;

	public static Quaternion Inverse(Quaternion rotation)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Inverse(ref Quaternion rotation, out Quaternion value)
	{
		value = default;
	}

	public static Quaternion Euler(float x, float y, float z)
	{
		return default;
	}

	private static Quaternion Internal_FromEulerRad(Vector3 euler)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Internal_FromEulerRad(ref Vector3 euler, out Quaternion value)
	{
		value = default;
	}

	public static Vector3 operator *(Quaternion rotation, Vector3 point)
	{
		return default;
	}

	public static bool operator ==(Quaternion lhs, Quaternion rhs)
	{
		return false;
	}

	public static bool operator !=(Quaternion lhs, Quaternion rhs)
	{
		return false;
	}

	public static float Dot(Quaternion a, Quaternion b)
	{
		return 0f;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

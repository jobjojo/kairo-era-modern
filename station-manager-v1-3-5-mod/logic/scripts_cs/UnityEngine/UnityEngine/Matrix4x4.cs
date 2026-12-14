using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 64)]
[UsedByNativeCode]
public struct Matrix4x4
{
	public float m00;

	public float m10;

	public float m20;

	public float m30;

	public float m01;

	public float m11;

	public float m21;

	public float m31;

	public float m02;

	public float m12;

	public float m22;

	public float m32;

	public float m03;

	public float m13;

	public float m23;

	public float m33;

	public Matrix4x4 inverse => default;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int row, int column)
	{
		return 0f;
	}

	public void set_Item(int row, int column, float value)
	{
	}

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public static Matrix4x4 identity => default;

	[ThreadAndSerializationSafe]
	public static Matrix4x4 Inverse(Matrix4x4 m)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_Inverse(ref Matrix4x4 m, out Matrix4x4 value)
	{
		value = default;
	}

	public void SetTRS(Vector3 pos, Quaternion q, Vector3 s)
	{
	}

	public static Matrix4x4 TRS(Vector3 pos, Quaternion q, Vector3 s)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_TRS(ref Vector3 pos, ref Quaternion q, ref Vector3 s, out Matrix4x4 value)
	{
		value = default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static Matrix4x4 operator *(Matrix4x4 lhs, Matrix4x4 rhs)
	{
		return default;
	}

	public Vector4 GetColumn(int i)
	{
		return default;
	}

	public void SetRow(int i, Vector4 v)
	{
	}

	public Vector3 MultiplyPoint(Vector3 v)
	{
		return default;
	}

	public Vector3 MultiplyPoint3x4(Vector3 v)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}

using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
public struct Single : IFormattable, IConvertible, IComparable, IComparable<float>, IEquatable<float>
{
	public const float Epsilon = 1E-45f;

	public const float MaxValue = 3.4028235E+38f;

	public const float MinValue = -3.4028235E+38f;

	public const float NaN = 0f / 0f;

	public const float PositiveInfinity = 1f / 0f;

	public const float NegativeInfinity = -1f / 0f;

	private const double MaxValueEpsilon = 3.6147112457961776E+29;

	internal float m_value;

	bool IConvertible.ToBoolean(IFormatProvider provider)
	{
		return false;
	}

	byte IConvertible.ToByte(IFormatProvider provider)
	{
		return 0;
	}

	char IConvertible.ToChar(IFormatProvider provider)
	{
		return '\0';
	}

	DateTime IConvertible.ToDateTime(IFormatProvider provider)
	{
		return default;
	}

	decimal IConvertible.ToDecimal(IFormatProvider provider)
	{
		return 0m;
	}

	double IConvertible.ToDouble(IFormatProvider provider)
	{
		return 0.0;
	}

	short IConvertible.ToInt16(IFormatProvider provider)
	{
		return 0;
	}

	int IConvertible.ToInt32(IFormatProvider provider)
	{
		return 0;
	}

	long IConvertible.ToInt64(IFormatProvider provider)
	{
		return 0L;
	}

	sbyte IConvertible.ToSByte(IFormatProvider provider)
	{
		return 0;
	}

	float IConvertible.ToSingle(IFormatProvider provider)
	{
		return 0f;
	}

	object IConvertible.ToType(Type targetType, IFormatProvider provider)
	{
		return null;
	}

	ushort IConvertible.ToUInt16(IFormatProvider provider)
	{
		return 0;
	}

	uint IConvertible.ToUInt32(IFormatProvider provider)
	{
		return 0u;
	}

	ulong IConvertible.ToUInt64(IFormatProvider provider)
	{
		return 0uL;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public int CompareTo(float value)
	{
		return 0;
	}

	public bool Equals(float obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool IsInfinity(float f)
	{
		return false;
	}

	public static bool IsNaN(float f)
	{
		return false;
	}

	public static bool IsNegativeInfinity(float f)
	{
		return false;
	}

	public static bool IsPositiveInfinity(float f)
	{
		return false;
	}

	public static float Parse(string s)
	{
		return 0f;
	}

	public static float Parse(string s, IFormatProvider provider)
	{
		return 0f;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}
}

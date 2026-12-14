using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
public struct Boolean : IConvertible, IComparable, IComparable<bool>, IEquatable<bool>
{
	public static readonly string FalseString;

	public static readonly string TrueString;

	internal bool m_value;

	object IConvertible.ToType(Type targetType, IFormatProvider provider)
	{
		return null;
	}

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

	public int CompareTo(object obj)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public int CompareTo(bool value)
	{
		return 0;
	}

	public bool Equals(bool obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool Parse(string value)
	{
		return false;
	}

	public static bool TryParse(string value, out bool result)
	{
		result = default;
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}
}

using System.Globalization;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 8)]
public struct UInt64 : IFormattable, IConvertible, IComparable, IComparable<ulong>, IEquatable<ulong>
{
	internal ulong m_value;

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

	public override int GetHashCode()
	{
		return 0;
	}

	public int CompareTo(ulong value)
	{
		return 0;
	}

	public bool Equals(ulong obj)
	{
		return false;
	}

	public static ulong Parse(string s)
	{
		return 0uL;
	}

	public static ulong Parse(string s, IFormatProvider provider)
	{
		return 0uL;
	}

	internal static bool Parse(string s, NumberStyles style, IFormatProvider provider, bool tryParse, out ulong result, out Exception exc)
	{
		result = default;
		exc = null;
		return false;
	}

	public static ulong Parse(string s, NumberStyles style, IFormatProvider provider)
	{
		return 0uL;
	}

	public static bool TryParse(string s, out ulong result)
	{
		result = default;
		return false;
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
}

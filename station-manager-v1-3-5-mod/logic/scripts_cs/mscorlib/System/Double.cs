using System.Globalization;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 8)]
public struct Double : IFormattable, IConvertible, IComparable, IComparable<double>, IEquatable<double>
{
	public const double Epsilon = 5E-324;

	public const double MaxValue = 1.7976931348623157E+308;

	public const double MinValue = -1.7976931348623157E+308;

	public const double NaN = 0.0 / 0.0;

	public const double NegativeInfinity = -1.0 / 0.0;

	public const double PositiveInfinity = 1.0 / 0.0;

	private const int State_AllowSign = 1;

	private const int State_Digits = 2;

	private const int State_Decimal = 3;

	private const int State_ExponentSign = 4;

	private const int State_Exponent = 5;

	private const int State_ConsumeWhiteSpace = 6;

	private const int State_Exit = 7;

	internal double m_value;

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

	public int CompareTo(object value)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public int CompareTo(double value)
	{
		return 0;
	}

	public bool Equals(double obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool IsInfinity(double d)
	{
		return false;
	}

	public static bool IsNaN(double d)
	{
		return false;
	}

	public static bool IsNegativeInfinity(double d)
	{
		return false;
	}

	public static bool IsPositiveInfinity(double d)
	{
		return false;
	}

	public static double Parse(string s)
	{
		return 0.0;
	}

	public static double Parse(string s, IFormatProvider provider)
	{
		return 0.0;
	}

	public static double Parse(string s, NumberStyles style, IFormatProvider provider)
	{
		return 0.0;
	}

	internal static bool Parse(string s, NumberStyles style, IFormatProvider provider, bool tryParse, out double result, out Exception exc)
	{
		result = default;
		exc = null;
		return false;
	}

	private static bool TryParseStringConstant(string format, string s, int start, int end)
	{
		return false;
	}

	private unsafe static bool ParseImpl(byte* byte_ptr, out double value)
	{
		value = default;
		return false;
	}

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result)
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

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 1)]
public struct Char : IConvertible, IComparable, IComparable<char>, IEquatable<char>
{
	public const char MaxValue = '\uffff';

	public const char MinValue = '\0';

	internal char m_value;

	private unsafe static readonly byte* category_data;

	private unsafe static readonly byte* numeric_data;

	private unsafe static readonly double* numeric_data_values;

	private unsafe static readonly ushort* to_lower_data_low;

	private unsafe static readonly ushort* to_lower_data_high;

	private unsafe static readonly ushort* to_upper_data_low;

	private unsafe static readonly ushort* to_upper_data_high;

	static Char()
	{
	}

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

	private unsafe static void GetDataTablePointers(out byte* category_data, out byte* numeric_data, out double* numeric_data_values, out ushort* to_lower_data_low, out ushort* to_lower_data_high, out ushort* to_upper_data_low, out ushort* to_upper_data_high)
	{
		System.Runtime.CompilerServices.Unsafe.As<byte*, @null>(ref category_data) = null;
		System.Runtime.CompilerServices.Unsafe.As<byte*, @null>(ref numeric_data) = null;
		System.Runtime.CompilerServices.Unsafe.As<double*, @null>(ref numeric_data_values) = null;
		System.Runtime.CompilerServices.Unsafe.As<ushort*, @null>(ref to_lower_data_low) = null;
		System.Runtime.CompilerServices.Unsafe.As<ushort*, @null>(ref to_lower_data_high) = null;
		System.Runtime.CompilerServices.Unsafe.As<ushort*, @null>(ref to_upper_data_low) = null;
		System.Runtime.CompilerServices.Unsafe.As<ushort*, @null>(ref to_upper_data_high) = null;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public int CompareTo(char value)
	{
		return 0;
	}

	public bool Equals(char obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static UnicodeCategory GetUnicodeCategory(char c)
	{
		return UnicodeCategory.UppercaseLetter;
	}

	public static bool IsDigit(char c)
	{
		return false;
	}

	public static bool IsLetter(char c)
	{
		return false;
	}

	public static bool IsLetterOrDigit(char c)
	{
		return false;
	}

	public static bool IsLower(char c)
	{
		return false;
	}

	public static bool IsNumber(char c)
	{
		return false;
	}

	public static bool IsSurrogate(char c)
	{
		return false;
	}

	public static bool IsUpper(char c)
	{
		return false;
	}

	public static bool IsWhiteSpace(char c)
	{
		return false;
	}

	public static bool IsWhiteSpace(string s, int index)
	{
		return false;
	}

	private static void CheckParameter(string s, int index)
	{
	}

	public static char Parse(string s)
	{
		return '\0';
	}

	public static char ToLower(char c)
	{
		return '\0';
	}

	public static char ToLowerInvariant(char c)
	{
		return '\0';
	}

	public static char ToLower(char c, CultureInfo culture)
	{
		return '\0';
	}

	public static char ToUpper(char c)
	{
		return '\0';
	}

	public static char ToUpperInvariant(char c)
	{
		return '\0';
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}
}

using System.Globalization;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 4)]
public struct Int32 : IFormattable, IConvertible, IComparable, IComparable<int>, IEquatable<int>
{
	public const int MaxValue = 2147483647;

	public const int MinValue = -2147483648;

	internal int m_value;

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

	public int CompareTo(int value)
	{
		return 0;
	}

	public bool Equals(int obj)
	{
		return false;
	}

	internal static bool ProcessTrailingWhitespace(bool tryParse, string s, int position, ref Exception exc)
	{
		return false;
	}

	internal static bool Parse(string s, bool tryParse, out int result, out Exception exc)
	{
		result = default;
		exc = null;
		return false;
	}

	public static int Parse(string s, IFormatProvider provider)
	{
		return 0;
	}

	public static int Parse(string s, NumberStyles style)
	{
		return 0;
	}

	internal static bool CheckStyle(NumberStyles style, bool tryParse, ref Exception exc)
	{
		return false;
	}

	internal static bool JumpOverWhite(ref int pos, string s, bool reportError, bool tryParse, ref Exception exc)
	{
		return false;
	}

	internal static void FindSign(ref int pos, string s, NumberFormatInfo nfi, ref bool foundSign, ref bool negative)
	{
	}

	internal static void FindCurrency(ref int pos, string s, NumberFormatInfo nfi, ref bool foundCurrency)
	{
	}

	internal static bool FindExponent(ref int pos, string s, ref int exponent, bool tryParse, ref Exception exc)
	{
		return false;
	}

	internal static bool FindOther(ref int pos, string s, string other)
	{
		return false;
	}

	internal static bool ValidDigit(char e, bool allowHex)
	{
		return false;
	}

	internal static Exception GetFormatException()
	{
		return null;
	}

	internal static bool Parse(string s, NumberStyles style, IFormatProvider fp, bool tryParse, out int result, out Exception exc)
	{
		result = default;
		exc = null;
		return false;
	}

	public static int Parse(string s)
	{
		return 0;
	}

	public static int Parse(string s, NumberStyles style, IFormatProvider provider)
	{
		return 0;
	}

	public static bool TryParse(string s, out int result)
	{
		result = default;
		return false;
	}

	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result)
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

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}
}

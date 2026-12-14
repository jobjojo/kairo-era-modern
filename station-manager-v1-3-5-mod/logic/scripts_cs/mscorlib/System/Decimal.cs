using System.Globalization;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 16)]
public struct Decimal : IFormattable, IConvertible, IComparable, IComparable<decimal>, IEquatable<decimal>
{
	public static readonly decimal MinValue;

	public static readonly decimal MaxValue;

	public static readonly decimal MinusOne;

	public static readonly decimal One;

	private static readonly decimal MaxValueDiv10;

	private uint flags = 0u;

	private uint hi = 0u;

	private uint lo = 0u;

	private uint mid = 0u;

	public Decimal(int lo, int mid, int hi, bool isNegative, byte scale)
	{
	}

	public Decimal(int value)
	{
	}

	public Decimal(uint value)
	{
	}

	public Decimal(long value)
	{
	}

	public Decimal(ulong value)
	{
	}

	public Decimal(float value)
	{
	}

	public Decimal(double value)
	{
	}

	public Decimal(int[] bits)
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

	public static int[] GetBits(decimal d)
	{
		return null;
	}

	public static decimal Add(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal Subtract(decimal d1, decimal d2)
	{
		return 0m;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static ulong u64(decimal value)
	{
		return 0uL;
	}

	private static long s64(decimal value)
	{
		return 0L;
	}

	public static bool Equals(decimal d1, decimal d2)
	{
		return false;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	private bool IsZero()
	{
		return false;
	}

	public static decimal Floor(decimal d)
	{
		return 0m;
	}

	public static decimal Multiply(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal Divide(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static int Compare(decimal d1, decimal d2)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(decimal value)
	{
		return 0;
	}

	public bool Equals(decimal value)
	{
		return false;
	}

	public static decimal Parse(string s)
	{
		return 0m;
	}

	public static decimal Parse(string s, IFormatProvider provider)
	{
		return 0m;
	}

	private static void ThrowAtPos(int pos)
	{
	}

	private static void ThrowInvalidExp()
	{
	}

	private static string stripStyles(string s, NumberStyles style, NumberFormatInfo nfi, out int decPos, out bool isNegative, out bool expFlag, out int exp, bool throwex)
	{
		decPos = default;
		isNegative = default;
		expFlag = default;
		exp = default;
		return null;
	}

	public static decimal Parse(string s, NumberStyles style, IFormatProvider provider)
	{
		return 0m;
	}

	public static bool TryParse(string s, out decimal result)
	{
		result = 0m;
		return false;
	}

	private static bool PerformParse(string s, NumberStyles style, IFormatProvider provider, out decimal res, bool throwex)
	{
		res = 0m;
		return false;
	}

	public static double ToDouble(decimal d)
	{
		return 0.0;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	private static int decimal2UInt64(ref decimal val, out ulong result)
	{
		result = default;
		return 0;
	}

	private static int decimal2Int64(ref decimal val, out long result)
	{
		result = default;
		return 0;
	}

	private static int decimalIncr(ref decimal d1, ref decimal d2)
	{
		return 0;
	}

	internal static int string2decimal(out decimal val, string sDigits, uint decPos, int sign)
	{
		val = 0m;
		return 0;
	}

	internal static int decimalSetExponent(ref decimal val, int exp)
	{
		return 0;
	}

	private static double decimal2double(ref decimal val)
	{
		return 0.0;
	}

	private static void decimalFloorAndTrunc(ref decimal val, int floorFlag)
	{
	}

	private static int decimalMult(ref decimal pd1, ref decimal pd2)
	{
		return 0;
	}

	private static int decimalDiv(out decimal pc, ref decimal pa, ref decimal pb)
	{
		pc = 0m;
		return 0;
	}

	private static int decimalCompare(ref decimal d1, ref decimal d2)
	{
		return 0;
	}

	public static decimal operator ++(decimal d)
	{
		return 0m;
	}

	public static decimal operator -(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal operator *(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static decimal operator /(decimal d1, decimal d2)
	{
		return 0m;
	}

	public static explicit operator byte(decimal value)
	{
		return 0;
	}

	public static explicit operator sbyte(decimal value)
	{
		return 0;
	}

	public static explicit operator short(decimal value)
	{
		return 0;
	}

	public static explicit operator ushort(decimal value)
	{
		return 0;
	}

	public static explicit operator int(decimal value)
	{
		return 0;
	}

	public static explicit operator uint(decimal value)
	{
		return 0u;
	}

	public static explicit operator long(decimal value)
	{
		return 0L;
	}

	public static explicit operator ulong(decimal value)
	{
		return 0uL;
	}

	public static implicit operator decimal(byte value)
	{
		return 0m;
	}

	public static implicit operator decimal(sbyte value)
	{
		return 0m;
	}

	public static implicit operator decimal(short value)
	{
		return 0m;
	}

	public static implicit operator decimal(ushort value)
	{
		return 0m;
	}

	public static implicit operator decimal(int value)
	{
		return 0m;
	}

	public static implicit operator decimal(uint value)
	{
		return 0m;
	}

	public static implicit operator decimal(long value)
	{
		return 0m;
	}

	public static implicit operator decimal(ulong value)
	{
		return 0m;
	}

	public static explicit operator decimal(float value)
	{
		return 0m;
	}

	public static explicit operator decimal(double value)
	{
		return 0m;
	}

	public static explicit operator float(decimal value)
	{
		return 0f;
	}

	public static explicit operator double(decimal value)
	{
		return 0.0;
	}

	public static bool operator !=(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator ==(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator >(decimal d1, decimal d2)
	{
		return false;
	}

	public static bool operator <(decimal d1, decimal d2)
	{
		return false;
	}
}

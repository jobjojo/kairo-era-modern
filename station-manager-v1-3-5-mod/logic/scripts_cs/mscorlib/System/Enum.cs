using System.Collections;

namespace System;

[Serializable]
public abstract class Enum : ValueType, IFormattable, IConvertible, IComparable
{
	private static char[] split_char;

	private object Value => null;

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

	public TypeCode GetTypeCode()
	{
		return TypeCode.Empty;
	}

	private object get_value()
	{
		return null;
	}

	public static Array GetValues(Type enumType)
	{
		return null;
	}

	private static int FindPosition(object value, Array values)
	{
		return 0;
	}

	public static string GetName(Type enumType, object value)
	{
		return null;
	}

	public static bool IsDefined(Type enumType, object value)
	{
		return false;
	}

	private static Type get_underlying_type(Type enumType)
	{
		return null;
	}

	public static Type GetUnderlyingType(Type enumType)
	{
		return null;
	}

	public static object Parse(Type enumType, string value)
	{
		return null;
	}

	private static int FindName(Hashtable name_hash, string[] names, string name, bool ignoreCase)
	{
		return 0;
	}

	private static ulong GetValue(object value, TypeCode typeCode)
	{
		return 0uL;
	}

	public static object Parse(Type enumType, string value, bool ignoreCase)
	{
		return null;
	}

	private int compare_value_to(object other)
	{
		return 0;
	}

	public int CompareTo(object target)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	[Obsolete]
	public string ToString(IFormatProvider provider)
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	[Obsolete]
	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public static object ToObject(Type enumType, byte value)
	{
		return null;
	}

	public static object ToObject(Type enumType, short value)
	{
		return null;
	}

	public static object ToObject(Type enumType, int value)
	{
		return null;
	}

	public static object ToObject(Type enumType, long value)
	{
		return null;
	}

	public static object ToObject(Type enumType, object value)
	{
		return null;
	}

	public static object ToObject(Type enumType, sbyte value)
	{
		return null;
	}

	public static object ToObject(Type enumType, ushort value)
	{
		return null;
	}

	public static object ToObject(Type enumType, uint value)
	{
		return null;
	}

	public static object ToObject(Type enumType, ulong value)
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	private int get_hashcode()
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static string FormatSpecifier_X(Type enumType, object value, bool upper)
	{
		return null;
	}

	private static string FormatFlags(Type enumType, object value)
	{
		return null;
	}

	public static string Format(Type enumType, object value, string format)
	{
		return null;
	}
}

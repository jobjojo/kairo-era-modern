using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System;

[Serializable]
public sealed class String : IConvertible, IComparable, IEnumerable, ICloneable, IComparable<string>, IEquatable<string>, IEnumerable<char>
{
	[NonSerialized]
	private int length;

	[NonSerialized]
	private char start_char;

	public static readonly string Empty;

	private static readonly char[] WhiteChars;

	// C# has no syntax for parameterized property 'Chars'.
	public char get_Chars(int index)
	{
		return '\0';
	}

	public int Length => 0;

	public unsafe String(char* value, int startIndex, int length)
	{
	}

	public String(char[] value, int startIndex, int length)
	{
	}

	public String(char[] value)
	{
	}

	public String(char c, int count)
	{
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

	IEnumerator<char> IEnumerable<char>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public static bool Equals(string a, string b)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(string value)
	{
		return false;
	}

	public object Clone()
	{
		return null;
	}

	public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
	{
	}

	public char[] ToCharArray()
	{
		return null;
	}

	public char[] ToCharArray(int startIndex, int length)
	{
		return null;
	}

	public string[] Split(params char[] separator)
	{
		return null;
	}

	public string[] Split(char[] separator, int count)
	{
		return null;
	}

	public string[] Split(char[] separator, int count, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(string[] separator, int count, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(char[] separator, StringSplitOptions options)
	{
		return null;
	}

	public string[] Split(string[] separator, StringSplitOptions options)
	{
		return null;
	}

	public string Substring(int startIndex)
	{
		return null;
	}

	public string Substring(int startIndex, int length)
	{
		return null;
	}

	internal string SubstringUnchecked(int startIndex, int length)
	{
		return null;
	}

	public string Trim()
	{
		return null;
	}

	public string Trim(params char[] trimChars)
	{
		return null;
	}

	public string TrimStart(params char[] trimChars)
	{
		return null;
	}

	public string TrimEnd(params char[] trimChars)
	{
		return null;
	}

	private int FindNotWhiteSpace(int pos, int target, int change)
	{
		return 0;
	}

	private int FindNotInTable(int pos, int target, int change, char[] table)
	{
		return 0;
	}

	public static int Compare(string strA, string strB)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, bool ignoreCase)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, bool ignoreCase, CultureInfo culture)
	{
		return 0;
	}

	public static int Compare(string strA, int indexA, string strB, int indexB, int length, bool ignoreCase, CultureInfo culture)
	{
		return 0;
	}

	public static int Compare(string strA, string strB, StringComparison comparisonType)
	{
		return 0;
	}

	public bool Equals(string value, StringComparison comparisonType)
	{
		return false;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(string strB)
	{
		return 0;
	}

	public static int CompareOrdinal(string strA, int indexA, string strB, int indexB, int length)
	{
		return 0;
	}

	internal static int CompareOrdinalUnchecked(string strA, int indexA, int lenA, string strB, int indexB, int lenB)
	{
		return 0;
	}

	internal static int CompareOrdinalCaseInsensitiveUnchecked(string strA, int indexA, int lenA, string strB, int indexB, int lenB)
	{
		return 0;
	}

	public bool EndsWith(string value)
	{
		return false;
	}

	public bool EndsWith(string value, bool ignoreCase, CultureInfo culture)
	{
		return false;
	}

	public int IndexOfAny(char[] anyOf)
	{
		return 0;
	}

	public int IndexOfAny(char[] anyOf, int startIndex)
	{
		return 0;
	}

	public int IndexOfAny(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	private int IndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	public int IndexOf(string value, StringComparison comparisonType)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex, StringComparison comparisonType)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex, int count, StringComparison comparisonType)
	{
		return 0;
	}

	internal int IndexOfOrdinal(string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	internal int IndexOfOrdinalUnchecked(string value, int startIndex, int count)
	{
		return 0;
	}

	internal int IndexOfOrdinalIgnoreCaseUnchecked(string value, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOf(string value, StringComparison comparisonType)
	{
		return 0;
	}

	public int LastIndexOf(string value, int startIndex, StringComparison comparisonType)
	{
		return 0;
	}

	public int LastIndexOf(string value, int startIndex, int count, StringComparison comparisonType)
	{
		return 0;
	}

	internal int LastIndexOfOrdinal(string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	internal int LastIndexOfOrdinalUnchecked(string value, int startIndex, int count)
	{
		return 0;
	}

	internal int LastIndexOfOrdinalIgnoreCaseUnchecked(string value, int startIndex, int count)
	{
		return 0;
	}

	public int IndexOf(char value)
	{
		return 0;
	}

	public int IndexOf(char value, int startIndex)
	{
		return 0;
	}

	public int IndexOf(char value, int startIndex, int count)
	{
		return 0;
	}

	internal int IndexOfUnchecked(char value, int startIndex, int count)
	{
		return 0;
	}

	public int IndexOf(string value)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex)
	{
		return 0;
	}

	public int IndexOf(string value, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf, int startIndex)
	{
		return 0;
	}

	public int LastIndexOfAny(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	private int LastIndexOfAnyUnchecked(char[] anyOf, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOf(char value)
	{
		return 0;
	}

	public int LastIndexOf(char value, int startIndex)
	{
		return 0;
	}

	public int LastIndexOf(char value, int startIndex, int count)
	{
		return 0;
	}

	internal int LastIndexOfUnchecked(char value, int startIndex, int count)
	{
		return 0;
	}

	public int LastIndexOf(string value)
	{
		return 0;
	}

	public int LastIndexOf(string value, int startIndex)
	{
		return 0;
	}

	public int LastIndexOf(string value, int startIndex, int count)
	{
		return 0;
	}

	public bool Contains(string value)
	{
		return false;
	}

	public static bool IsNullOrEmpty(string value)
	{
		return false;
	}

	public string Normalize()
	{
		return null;
	}

	public string Normalize(NormalizationForm normalizationForm)
	{
		return null;
	}

	public bool IsNormalized()
	{
		return false;
	}

	public bool IsNormalized(NormalizationForm normalizationForm)
	{
		return false;
	}

	public string Remove(int startIndex)
	{
		return null;
	}

	public string PadLeft(int totalWidth)
	{
		return null;
	}

	public string PadLeft(int totalWidth, char paddingChar)
	{
		return null;
	}

	public string PadRight(int totalWidth)
	{
		return null;
	}

	public string PadRight(int totalWidth, char paddingChar)
	{
		return null;
	}

	public bool StartsWith(string value)
	{
		return false;
	}

	public bool StartsWith(string value, StringComparison comparisonType)
	{
		return false;
	}

	public bool EndsWith(string value, StringComparison comparisonType)
	{
		return false;
	}

	public bool StartsWith(string value, bool ignoreCase, CultureInfo culture)
	{
		return false;
	}

	public string Replace(char oldChar, char newChar)
	{
		return null;
	}

	public string Replace(string oldValue, string newValue)
	{
		return null;
	}

	private string ReplaceUnchecked(string oldValue, string newValue)
	{
		return null;
	}

	private string ReplaceFallback(string oldValue, string newValue, int testedCount)
	{
		return null;
	}

	public string Remove(int startIndex, int count)
	{
		return null;
	}

	public string ToLower()
	{
		return null;
	}

	public string ToLower(CultureInfo culture)
	{
		return null;
	}

	public string ToLowerInvariant()
	{
		return null;
	}

	public string ToUpper()
	{
		return null;
	}

	public string ToUpper(CultureInfo culture)
	{
		return null;
	}

	public string ToUpperInvariant()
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

	public static string Format(string format, object arg0)
	{
		return null;
	}

	public static string Format(string format, object arg0, object arg1)
	{
		return null;
	}

	public static string Format(string format, object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string Format(string format, params object[] args)
	{
		return null;
	}

	public static string Format(IFormatProvider provider, string format, params object[] args)
	{
		return null;
	}

	internal static StringBuilder FormatHelper(StringBuilder result, IFormatProvider provider, string format, params object[] args)
	{
		return null;
	}

	public static string Concat(object arg0)
	{
		return null;
	}

	public static string Concat(object arg0, object arg1)
	{
		return null;
	}

	public static string Concat(object arg0, object arg1, object arg2)
	{
		return null;
	}

	public static string Concat(string str0, string str1)
	{
		return null;
	}

	public static string Concat(string str0, string str1, string str2)
	{
		return null;
	}

	public static string Concat(string str0, string str1, string str2, string str3)
	{
		return null;
	}

	public static string Concat(params object[] args)
	{
		return null;
	}

	public static string Concat(params string[] values)
	{
		return null;
	}

	private static string ConcatInternal(string[] values, int length)
	{
		return null;
	}

	public string Insert(int startIndex, string value)
	{
		return null;
	}

	public static string Join(string separator, string[] value)
	{
		return null;
	}

	public static string Join(string separator, string[] value, int startIndex, int count)
	{
		return null;
	}

	private static string JoinUnchecked(string separator, string[] value, int startIndex, int count)
	{
		return null;
	}

	public CharEnumerator GetEnumerator()
	{
		return null;
	}

	private static void ParseFormatSpecifier(string str, ref int ptr, out int n, out int width, out bool left_align, out string format)
	{
		n = default;
		width = default;
		left_align = default;
		format = null;
	}

	private static int ParseDecimal(string str, ref int ptr)
	{
		return 0;
	}

	internal void InternalSetChar(int idx, char val)
	{
	}

	internal void InternalSetLength(int newLength)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal int GetCaseInsensitiveHashCode()
	{
		return 0;
	}

	private unsafe string CreateString(sbyte* value)
	{
		return null;
	}

	private unsafe string CreateString(sbyte* value, int startIndex, int length)
	{
		return null;
	}

	private unsafe string CreateString(sbyte* value, int startIndex, int length, Encoding enc)
	{
		return null;
	}

	private unsafe string CreateString(char* value)
	{
		return null;
	}

	private unsafe string CreateString(char* value, int startIndex, int length)
	{
		return null;
	}

	private string CreateString(char[] val, int startIndex, int length)
	{
		return null;
	}

	private string CreateString(char[] val)
	{
		return null;
	}

	private string CreateString(char c, int count)
	{
		return null;
	}

	private unsafe static void memcpy4(byte* dest, byte* src, int size)
	{
	}

	private unsafe static void memcpy2(byte* dest, byte* src, int size)
	{
	}

	private unsafe static void memcpy1(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void memcpy(byte* dest, byte* src, int size)
	{
	}

	internal unsafe static void CharCopy(char* dest, char* src, int count)
	{
	}

	internal unsafe static void CharCopyReverse(char* dest, char* src, int count)
	{
	}

	internal static void CharCopy(string target, int targetIndex, string source, int sourceIndex, int count)
	{
	}

	internal static void CharCopy(string target, int targetIndex, char[] source, int sourceIndex, int count)
	{
	}

	internal static void CharCopyReverse(string target, int targetIndex, string source, int sourceIndex, int count)
	{
	}

	private string[] InternalSplit(char[] separator, int count, int options)
	{
		return null;
	}

	internal static string InternalAllocateStr(int length)
	{
		return null;
	}

	public static bool operator ==(string a, string b)
	{
		return false;
	}

	public static bool operator !=(string a, string b)
	{
		return false;
	}
}

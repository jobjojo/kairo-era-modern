using System.Globalization;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)3)]
public struct DateTime : IFormattable, IConvertible, IComparable, IComparable<DateTime>, IEquatable<DateTime>
{
	private enum Which
	{
		Day = 0,
		DayYear = 1,
		Month = 2,
		Year = 3
	}

	private const int dp400 = 146097;

	private const int dp100 = 36524;

	private const int dp4 = 1461;

	private const long w32file_epoch = 504911232000000000L;

	private const long MAX_VALUE_TICKS = 3155378975999999999L;

	internal const long UnixEpoch = 621355968000000000L;

	private const long ticks18991230 = 599264352000000000L;

	private const double OAMinValue = -657435.0;

	private const double OAMaxValue = 2958466.0;

	private const string formatExceptionMessage = "String was not recognized as a valid DateTime.";

	private TimeSpan ticks = default;

	private DateTimeKind kind = DateTimeKind.Unspecified;

	public static readonly DateTime MaxValue;

	public static readonly DateTime MinValue;

	private static readonly string[] ParseTimeFormats;

	private static readonly string[] ParseYearDayMonthFormats;

	private static readonly string[] ParseYearMonthDayFormats;

	private static readonly string[] ParseDayMonthYearFormats;

	private static readonly string[] ParseMonthDayYearFormats;

	private static readonly string[] MonthDayShortFormats;

	private static readonly string[] DayMonthShortFormats;

	private static readonly int[] daysmonth;

	private static readonly int[] daysmonthleap;

	private static object to_local_time_span_object;

	private static long last_now;

	public int Month => 0;

	public int Day => 0;

	public DayOfWeek DayOfWeek => DayOfWeek.Sunday;

	public int DayOfYear => 0;

	public TimeSpan TimeOfDay => default;

	public int Hour => 0;

	public int Minute => 0;

	public int Second => 0;

	public int Millisecond => 0;

	public static DateTime Now => default;

	public long Ticks => 0L;

	public static DateTime Today => default;

	public static DateTime UtcNow => default;

	public int Year => 0;

	public DateTimeKind Kind => DateTimeKind.Unspecified;

	public DateTime(long ticks)
	{
	}

	public DateTime(int year, int month, int day)
	{
	}

	public DateTime(int year, int month, int day, int hour, int minute, int second)
	{
	}

	public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
	{
	}

	internal DateTime(bool check, TimeSpan value)
	{
	}

	public DateTime(long ticks, DateTimeKind kind)
	{
	}

	public DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind)
	{
	}

	static DateTime()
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

	private static int AbsoluteDays(int year, int month, int day)
	{
		return 0;
	}

	private int FromTicks(Which what)
	{
		return 0;
	}

	internal static long GetTimeMonotonic()
	{
		return 0L;
	}

	internal static long GetNow()
	{
		return 0L;
	}

	public DateTime Add(TimeSpan value)
	{
		return default;
	}

	public DateTime AddDays(double value)
	{
		return default;
	}

	public DateTime AddTicks(long value)
	{
		return default;
	}

	public DateTime AddHours(double value)
	{
		return default;
	}

	public DateTime AddMilliseconds(double value)
	{
		return default;
	}

	public DateTime AddMinutes(double value)
	{
		return default;
	}

	public DateTime AddMonths(int months)
	{
		return default;
	}

	public DateTime AddSeconds(double value)
	{
		return default;
	}

	public DateTime AddYears(int value)
	{
		return default;
	}

	public static int Compare(DateTime t1, DateTime t2)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(DateTime value)
	{
		return 0;
	}

	public bool Equals(DateTime value)
	{
		return false;
	}

	public static DateTime FromBinary(long dateData)
	{
		return default;
	}

	public static DateTime SpecifyKind(DateTime value, DateTimeKind kind)
	{
		return default;
	}

	public static int DaysInMonth(int year, int month)
	{
		return 0;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	private void CheckDateTimeKind(DateTimeKind kind)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool IsLeapYear(int year)
	{
		return false;
	}

	public static DateTime Parse(string s)
	{
		return default;
	}

	public static DateTime Parse(string s, IFormatProvider provider)
	{
		return default;
	}

	public static DateTime Parse(string s, IFormatProvider provider, DateTimeStyles styles)
	{
		return default;
	}

	internal static bool CoreParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result, out DateTimeOffset dto, bool setExceptionOnError, ref Exception exception)
	{
		result = default;
		dto = default;
		return false;
	}

	private static string[] YearMonthDayFormats(DateTimeFormatInfo dfi, bool setExceptionOnError, ref Exception exc)
	{
		return null;
	}

	private static int _ParseNumber(string s, int valuePos, int min_digits, int digits, bool leadingzero, bool sloppy_parsing, out int num_parsed)
	{
		num_parsed = default;
		return 0;
	}

	private static int _ParseEnum(string s, int sPos, string[] values, string[] invValues, bool exact, out int num_parsed)
	{
		num_parsed = default;
		return 0;
	}

	private static bool _ParseString(string s, int sPos, int maxlength, string value, out int num_parsed)
	{
		num_parsed = default;
		return false;
	}

	private static bool _ParseAmPm(string s, int valuePos, int num, DateTimeFormatInfo dfi, bool exact, out int num_parsed, ref int ampm)
	{
		num_parsed = default;
		return false;
	}

	private static bool _ParseTimeSeparator(string s, int sPos, DateTimeFormatInfo dfi, bool exact, out int num_parsed)
	{
		num_parsed = default;
		return false;
	}

	private static bool _ParseDateSeparator(string s, int sPos, DateTimeFormatInfo dfi, bool exact, out int num_parsed)
	{
		num_parsed = default;
		return false;
	}

	private static bool IsLetter(string s, int pos)
	{
		return false;
	}

	private static bool _DoParse(string s, string firstPart, string secondPart, bool exact, out DateTime result, out DateTimeOffset dto, DateTimeFormatInfo dfi, DateTimeStyles style, bool firstPartIsDate, ref bool incompleteFormat, ref bool longYear)
	{
		result = default;
		dto = default;
		return false;
	}

	public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style)
	{
		return default;
	}

	public static DateTime ParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style)
	{
		return default;
	}

	private static void CheckStyle(DateTimeStyles style)
	{
	}

	private static bool ParseExact(string s, string[] formats, DateTimeFormatInfo dfi, DateTimeStyles style, out DateTime ret, bool exact, ref bool longYear, bool setExceptionOnError, ref Exception exception)
	{
		ret = default;
		return false;
	}

	public DateTime Subtract(TimeSpan value)
	{
		return default;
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

	public DateTime ToLocalTime()
	{
		return default;
	}

	public DateTime ToUniversalTime()
	{
		return default;
	}

	public static DateTime operator +(DateTime d, TimeSpan t)
	{
		return default;
	}

	public static bool operator ==(DateTime d1, DateTime d2)
	{
		return false;
	}

	public static bool operator >(DateTime t1, DateTime t2)
	{
		return false;
	}

	public static bool operator >=(DateTime t1, DateTime t2)
	{
		return false;
	}

	public static bool operator !=(DateTime d1, DateTime d2)
	{
		return false;
	}

	public static bool operator <(DateTime t1, DateTime t2)
	{
		return false;
	}

	public static bool operator <=(DateTime t1, DateTime t2)
	{
		return false;
	}

	public static TimeSpan operator -(DateTime d1, DateTime d2)
	{
		return default;
	}

	public static DateTime operator -(DateTime d, TimeSpan t)
	{
		return default;
	}
}

using System.Globalization;
using System.Text;

namespace System;

internal static class DateTimeUtils
{
	public static int CountRepeat(string fmt, int p, char c)
	{
		return 0;
	}

	public static void ZeroPad(StringBuilder output, int digits, int len)
	{
	}

	public static int ParseQuotedString(string fmt, int pos, StringBuilder output)
	{
		return 0;
	}

	public static string GetStandardPattern(char format, DateTimeFormatInfo dfi, out bool useutc, out bool use_invariant)
	{
		useutc = default;
		use_invariant = default;
		return null;
	}

	public static string GetStandardPattern(char format, DateTimeFormatInfo dfi, out bool useutc, out bool use_invariant, bool date_time_offset)
	{
		useutc = default;
		use_invariant = default;
		return null;
	}

	public static string ToString(DateTime dt, string format, DateTimeFormatInfo dfi)
	{
		return null;
	}

	public static string ToString(DateTime dt, TimeSpan? utc_offset, string format, DateTimeFormatInfo dfi)
	{
		return null;
	}
}

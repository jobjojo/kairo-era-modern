using System.Globalization;

namespace System;

[Serializable]
public abstract class TimeZone
{
	private static TimeZone currentTimeZone;

	[NonSerialized]
	private static object tz_lock;

	[NonSerialized]
	private static long timezone_check;

	public static TimeZone CurrentTimeZone => null;

	public abstract DaylightTime GetDaylightChanges(int year);

	public abstract TimeSpan GetUtcOffset(DateTime time);

	public virtual bool IsDaylightSavingTime(DateTime time)
	{
		return false;
	}

	public static bool IsDaylightSavingTime(DateTime time, DaylightTime daylightTimes)
	{
		return false;
	}

	public virtual DateTime ToLocalTime(DateTime time)
	{
		return default;
	}

	public virtual DateTime ToUniversalTime(DateTime time)
	{
		return default;
	}

	internal TimeSpan GetLocalTimeDiff(DateTime time)
	{
		return default;
	}

	internal TimeSpan GetLocalTimeDiff(DateTime time, TimeSpan utc_offset)
	{
		return default;
	}
}

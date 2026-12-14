using System.Runtime.InteropServices;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 8)]
public struct TimeSpan : IComparable, IComparable<TimeSpan>, IEquatable<TimeSpan>
{
	public const long TicksPerDay = 864000000000L;

	public const long TicksPerHour = 36000000000L;

	public const long TicksPerMillisecond = 10000L;

	public const long TicksPerMinute = 600000000L;

	public const long TicksPerSecond = 10000000L;

	public static readonly TimeSpan MaxValue;

	public static readonly TimeSpan MinValue;

	public static readonly TimeSpan Zero;

	private long _ticks = 0L;

	public int Days => 0;

	public int Hours => 0;

	public int Milliseconds => 0;

	public int Minutes => 0;

	public int Seconds => 0;

	public long Ticks => 0L;

	public double TotalDays => 0.0;

	public double TotalHours => 0.0;

	public double TotalMilliseconds => 0.0;

	public double TotalMinutes => 0.0;

	public double TotalSeconds => 0.0;

	public TimeSpan(long ticks)
	{
	}

	public TimeSpan(int hours, int minutes, int seconds)
	{
	}

	public TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds)
	{
	}

	static TimeSpan()
	{
	}

	internal static long CalculateTicks(int days, int hours, int minutes, int seconds, int milliseconds)
	{
		return 0L;
	}

	public TimeSpan Add(TimeSpan ts)
	{
		return default;
	}

	public static int Compare(TimeSpan t1, TimeSpan t2)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public int CompareTo(TimeSpan value)
	{
		return 0;
	}

	public bool Equals(TimeSpan obj)
	{
		return false;
	}

	public TimeSpan Duration()
	{
		return default;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public static TimeSpan FromDays(double value)
	{
		return default;
	}

	public static TimeSpan FromHours(double value)
	{
		return default;
	}

	public static TimeSpan FromMinutes(double value)
	{
		return default;
	}

	public static TimeSpan FromSeconds(double value)
	{
		return default;
	}

	public static TimeSpan FromMilliseconds(double value)
	{
		return default;
	}

	private static TimeSpan From(double value, long tickMultiplicator)
	{
		return default;
	}

	public static TimeSpan FromTicks(long value)
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public TimeSpan Negate()
	{
		return default;
	}

	public TimeSpan Subtract(TimeSpan ts)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public static TimeSpan operator +(TimeSpan t1, TimeSpan t2)
	{
		return default;
	}

	public static bool operator ==(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static bool operator >(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static bool operator >=(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static bool operator !=(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static bool operator <(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static bool operator <=(TimeSpan t1, TimeSpan t2)
	{
		return false;
	}

	public static TimeSpan operator -(TimeSpan t1, TimeSpan t2)
	{
		return default;
	}
}

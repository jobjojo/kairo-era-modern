using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
[StructLayout((LayoutKind)3)]
public struct DateTimeOffset : IFormattable, IComparable, ISerializable, IComparable<DateTimeOffset>, IEquatable<DateTimeOffset>, IDeserializationCallback
{
	public static readonly DateTimeOffset MaxValue;

	public static readonly DateTimeOffset MinValue;

	private DateTime dt = default;

	private TimeSpan utc_offset = default;

	public DateTime DateTime => default;

	public TimeSpan Offset => default;

	public DateTime UtcDateTime => default;

	public DateTimeOffset(DateTime dateTime)
	{
	}

	public DateTimeOffset(DateTime dateTime, TimeSpan offset)
	{
	}

	public DateTimeOffset(long ticks, TimeSpan offset)
	{
	}

	private DateTimeOffset(SerializationInfo info, StreamingContext context)
	{
	}

	static DateTimeOffset()
	{
	}

	int IComparable.CompareTo(object obj)
	{
		return 0;
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	[MonoTODO]
	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	public int CompareTo(DateTimeOffset other)
	{
		return 0;
	}

	public bool Equals(DateTimeOffset other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}

	public DateTimeOffset ToUniversalTime()
	{
		return default;
	}
}

using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class TimeZoneInfo : ISerializable, IDeserializationCallback, IEquatable<TimeZoneInfo>
{
	[Serializable]
	public sealed class AdjustmentRule : ISerializable, IDeserializationCallback, IEquatable<AdjustmentRule>
	{
		private DateTime dateEnd;

		private DateTime dateStart;

		private TimeSpan daylightDelta;

		private TransitionTime daylightTransitionEnd;

		private TransitionTime daylightTransitionStart;

		public DateTime DateEnd => default;

		public DateTime DateStart => default;

		public TimeSpan DaylightDelta => default;

		public bool Equals(AdjustmentRule other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		public void OnDeserialization(object sender)
		{
		}
	}

	[Serializable]
	public struct TransitionTime : ISerializable, IDeserializationCallback, IEquatable<TransitionTime>
	{
		private DateTime timeOfDay;

		private int month;

		private int day;

		private int week;

		private DayOfWeek dayOfWeek;

		private bool isFixedDateRule;

		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		public override bool Equals(object other)
		{
			return false;
		}

		public bool Equals(TransitionTime other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public void OnDeserialization(object sender)
		{
		}

		public static bool operator ==(TransitionTime t1, TransitionTime t2)
		{
			return false;
		}
	}

	private TimeSpan baseUtcOffset;

	private string daylightDisplayName;

	private string displayName;

	private string id;

	private string standardDisplayName;

	private bool disableDaylightSavingTime;

	private AdjustmentRule[] adjustmentRules;

	public TimeSpan BaseUtcOffset => default;

	public string DisplayName => null;

	public string Id => null;

	private TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
	{
	}

	public static DateTime ConvertTimeToUtc(DateTime dateTime)
	{
		return default;
	}

	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName)
	{
		return null;
	}

	public static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, AdjustmentRule[] adjustmentRules, bool disableDaylightSavingTime)
	{
		return null;
	}

	public bool Equals(TimeZoneInfo other)
	{
		return false;
	}

	public AdjustmentRule[] GetAdjustmentRules()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public bool HasSameRules(TimeZoneInfo other)
	{
		return false;
	}

	public void OnDeserialization(object sender)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

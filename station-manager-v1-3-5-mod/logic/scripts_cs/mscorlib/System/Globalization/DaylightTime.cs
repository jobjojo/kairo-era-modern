namespace System.Globalization;

[Serializable]
public class DaylightTime
{
	private DateTime m_start;

	private DateTime m_end;

	private TimeSpan m_delta;

	public DateTime Start => default;

	public DateTime End => default;

	public TimeSpan Delta => default;

	public DaylightTime(DateTime start, DateTime end, TimeSpan delta)
	{
	}
}

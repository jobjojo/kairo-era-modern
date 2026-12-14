namespace System.Globalization;

[Serializable]
[MonoTODO]
public class GregorianCalendar : Calendar
{
	[NonSerialized]
	internal GregorianCalendarTypes m_type;

	public override int[] Eras => null;

	public virtual GregorianCalendarTypes CalendarType
	{
		set
		{
		}
	}

	public GregorianCalendar(GregorianCalendarTypes type)
	{
	}

	public GregorianCalendar()
	{
	}

	public override int GetDayOfMonth(DateTime time)
	{
		return 0;
	}

	public override DayOfWeek GetDayOfWeek(DateTime time)
	{
		return DayOfWeek.Sunday;
	}

	public override int GetEra(DateTime time)
	{
		return 0;
	}

	public override int GetMonth(DateTime time)
	{
		return 0;
	}

	public override int GetYear(DateTime time)
	{
		return 0;
	}
}

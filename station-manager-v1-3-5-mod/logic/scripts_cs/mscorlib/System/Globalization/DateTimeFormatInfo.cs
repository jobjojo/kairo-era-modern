namespace System.Globalization;

[Serializable]
public sealed class DateTimeFormatInfo : ICloneable, IFormatProvider
{
	private const string _RoundtripPattern = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.fffffffK";

	private static readonly string MSG_READONLY;

	private static readonly string MSG_ARRAYSIZE_MONTH;

	private static readonly string MSG_ARRAYSIZE_DAY;

	private static readonly string[] INVARIANT_ABBREVIATED_DAY_NAMES;

	private static readonly string[] INVARIANT_DAY_NAMES;

	private static readonly string[] INVARIANT_ABBREVIATED_MONTH_NAMES;

	private static readonly string[] INVARIANT_MONTH_NAMES;

	private static readonly string[] INVARIANT_SHORT_DAY_NAMES;

	private static DateTimeFormatInfo theInvariantDateTimeFormatInfo;

	private bool m_isReadOnly;

	private string amDesignator;

	private string pmDesignator;

	private string dateSeparator;

	private string timeSeparator;

	private string shortDatePattern;

	private string longDatePattern;

	private string shortTimePattern;

	private string longTimePattern;

	private string monthDayPattern;

	private string yearMonthPattern;

	private string fullDateTimePattern;

	private string _RFC1123Pattern;

	private string _SortableDateTimePattern;

	private string _UniversalSortableDateTimePattern;

	private int firstDayOfWeek;

	private Calendar calendar;

	private int calendarWeekRule;

	private string[] abbreviatedDayNames;

	private string[] dayNames;

	private string[] monthNames;

	private string[] abbreviatedMonthNames;

	private string[] allShortDatePatterns;

	private string[] allLongDatePatterns;

	private string[] allShortTimePatterns;

	private string[] allLongTimePatterns;

	private string[] monthDayPatterns;

	private string[] yearMonthPatterns;

	private string[] shortDayNames;

	private int nDataItem;

	private bool m_useUserOverride;

	private bool m_isDefaultCalendar;

	private int CultureID;

	private bool bUseCalendarInfo;

	private string generalShortTimePattern;

	private string generalLongTimePattern;

	private string[] m_eraNames;

	private string[] m_abbrevEraNames;

	private string[] m_abbrevEnglishEraNames;

	private string[] m_dateWords;

	private int[] optionalCalendars;

	private string[] m_superShortDayNames;

	private string[] genitiveMonthNames;

	private string[] m_genitiveAbbreviatedMonthNames;

	private string[] leapYearMonthNames;

	private DateTimeFormatFlags formatFlags;

	private string m_name;

	private string[] all_date_time_patterns;

	public bool IsReadOnly => false;

	internal string[] RawAbbreviatedDayNames => null;

	internal string[] RawAbbreviatedMonthNames => null;

	internal string[] RawDayNames => null;

	internal string[] RawMonthNames => null;

	public string AMDesignator => null;

	public string PMDesignator => null;

	public string DateSeparator => null;

	public string TimeSeparator => null;

	public string LongDatePattern => null;

	public string ShortDatePattern => null;

	public string ShortTimePattern => null;

	public string LongTimePattern => null;

	public string MonthDayPattern => null;

	public string YearMonthPattern => null;

	public string FullDateTimePattern => null;

	public static DateTimeFormatInfo CurrentInfo => null;

	public static DateTimeFormatInfo InvariantInfo => null;

	public Calendar Calendar
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string RFC1123Pattern => null;

	internal string RoundtripPattern => null;

	public string SortableDateTimePattern => null;

	public string UniversalSortableDateTimePattern => null;

	internal DateTimeFormatInfo(bool read_only)
	{
	}

	public DateTimeFormatInfo()
	{
	}

	public static DateTimeFormatInfo GetInstance(IFormatProvider provider)
	{
		return null;
	}

	public static DateTimeFormatInfo ReadOnly(DateTimeFormatInfo dtfi)
	{
		return null;
	}

	public object Clone()
	{
		return null;
	}

	public object GetFormat(Type formatType)
	{
		return null;
	}

	public string GetAbbreviatedMonthName(int month)
	{
		return null;
	}

	public string GetEraName(int era)
	{
		return null;
	}

	public string GetMonthName(int month)
	{
		return null;
	}

	internal string[] GetAllDateTimePatternsInternal()
	{
		return null;
	}

	private void FillAllDateTimePatterns()
	{
	}

	internal string[] GetAllRawDateTimePatterns(char format)
	{
		return null;
	}

	public string GetDayName(DayOfWeek dayofweek)
	{
		return null;
	}

	public string GetAbbreviatedDayName(DayOfWeek dayofweek)
	{
		return null;
	}

	private void FillInvariantPatterns()
	{
	}

	private string[] PopulateCombinedList(string[] dates, string[] times)
	{
		return null;
	}
}

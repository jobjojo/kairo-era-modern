namespace System.Globalization;

internal class CCGregorianCalendar
{
	public static bool is_leap_year(int year)
	{
		return false;
	}

	public static int fixed_from_dmy(int day, int month, int year)
	{
		return 0;
	}

	public static int year_from_fixed(int date)
	{
		return 0;
	}

	public static void my_from_fixed(out int month, out int year, int date)
	{
		month = default;
		year = default;
	}

	public static void dmy_from_fixed(out int day, out int month, out int year, int date)
	{
		day = default;
		month = default;
		year = default;
	}

	public static int month_from_fixed(int date)
	{
		return 0;
	}

	public static int day_from_fixed(int date)
	{
		return 0;
	}

	public static int GetDayOfMonth(DateTime time)
	{
		return 0;
	}

	public static int GetMonth(DateTime time)
	{
		return 0;
	}

	public static int GetYear(DateTime time)
	{
		return 0;
	}
}

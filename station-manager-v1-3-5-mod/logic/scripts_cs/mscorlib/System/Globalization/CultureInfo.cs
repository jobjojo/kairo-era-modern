using System.Collections;

namespace System.Globalization;

[Serializable]
public class CultureInfo : ICloneable, IFormatProvider
{
	private const int NumOptionalCalendars = 5;

	private const int GregorianTypeMask = 16777215;

	private const int CalendarTypeBits = 24;

	private const int InvariantCultureId = 127;

	private static CultureInfo invariant_culture_info;

	private static object shared_table_lock;

	internal static int BootstrapCultureID;

	private bool m_isReadOnly;

	private int cultureID;

	[NonSerialized]
	private int parent_lcid;

	[NonSerialized]
	private int specific_lcid;

	[NonSerialized]
	private int datetime_index;

	[NonSerialized]
	private int number_index;

	private bool m_useUserOverride;

	[NonSerialized]
	private NumberFormatInfo numInfo;

	private DateTimeFormatInfo dateTimeInfo;

	private TextInfo textInfo;

	private string m_name;

	[NonSerialized]
	private string displayname;

	[NonSerialized]
	private string englishname;

	[NonSerialized]
	private string nativename;

	[NonSerialized]
	private string iso3lang;

	[NonSerialized]
	private string iso2lang;

	[NonSerialized]
	private string icu_name;

	[NonSerialized]
	private string win3lang;

	[NonSerialized]
	private string territory;

	private CompareInfo compareInfo;

	[NonSerialized]
	private unsafe readonly int* calendar_data;

	[NonSerialized]
	private unsafe readonly void* textinfo_data;

	[NonSerialized]
	private Calendar[] optional_calendars;

	[NonSerialized]
	private CultureInfo parent_culture;

	private int m_dataItem;

	private Calendar calendar;

	[NonSerialized]
	private bool constructed;

	[NonSerialized]
	internal byte[] cached_serialized_form;

	private static readonly string MSG_READONLY;

	private static Hashtable shared_by_number;

	private static Hashtable shared_by_name;

	public static CultureInfo InvariantCulture => null;

	public static CultureInfo CurrentCulture => null;

	public static CultureInfo CurrentUICulture => null;

	internal string Territory => null;

	public virtual int LCID => 0;

	public virtual string Name => null;

	public virtual CultureInfo Parent => null;

	public virtual TextInfo TextInfo => null;

	internal string IcuName => null;

	public virtual CompareInfo CompareInfo => null;

	public virtual bool IsNeutralCulture => false;

	public virtual NumberFormatInfo NumberFormat
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual DateTimeFormatInfo DateTimeFormat
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsReadOnly => false;

	public CultureInfo(int culture)
	{
	}

	public CultureInfo(int culture, bool useUserOverride)
	{
	}

	private CultureInfo(int culture, bool useUserOverride, bool read_only)
	{
	}

	private CultureInfo(string name, bool useUserOverride, bool read_only)
	{
	}

	private CultureInfo()
	{
	}

	static CultureInfo()
	{
	}

	internal static CultureInfo ConstructCurrentCulture()
	{
		return null;
	}

	internal static CultureInfo ConstructCurrentUICulture()
	{
		return null;
	}

	public virtual object Clone()
	{
		return null;
	}

	public override bool Equals(object value)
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

	internal void CheckNeutral()
	{
	}

	public virtual object GetFormat(Type formatType)
	{
		return null;
	}

	private void Construct()
	{
	}

	private bool ConstructInternalLocaleFromName(string locale)
	{
		return false;
	}

	private bool ConstructInternalLocaleFromLcid(int lcid)
	{
		return false;
	}

	private static bool ConstructInternalLocaleFromCurrentLocale(CultureInfo ci)
	{
		return false;
	}

	private bool construct_internal_locale_from_lcid(int lcid)
	{
		return false;
	}

	private bool construct_internal_locale_from_name(string name)
	{
		return false;
	}

	private static bool construct_internal_locale_from_current_locale(CultureInfo ci)
	{
		return false;
	}

	private void construct_datetime_format()
	{
	}

	private void construct_number_format()
	{
	}

	private void ConstructInvariant(bool read_only)
	{
	}

	private TextInfo CreateTextInfo(bool readOnly)
	{
		return null;
	}

	private static void insert_into_shared_tables(CultureInfo c)
	{
	}

	public static CultureInfo GetCultureInfo(int culture)
	{
		return null;
	}

	public static CultureInfo GetCultureInfo(string name)
	{
		return null;
	}

	internal static CultureInfo CreateCulture(string name, bool reference)
	{
		return null;
	}
}

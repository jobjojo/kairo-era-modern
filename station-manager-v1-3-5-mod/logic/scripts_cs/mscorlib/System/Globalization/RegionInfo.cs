namespace System.Globalization;

[Serializable]
public class RegionInfo
{
	private static RegionInfo currentRegion;

	private int lcid;

	private int regionId;

	private string iso2Name;

	private string iso3Name;

	private string win3Name;

	private string englishName;

	private string currencySymbol;

	private string isoCurrencySymbol;

	private string currencyEnglishName;

	public static RegionInfo CurrentRegion => null;

	public virtual string CurrencyEnglishName => null;

	public virtual string CurrencySymbol => null;

	[MonoTODO]
	public virtual string DisplayName => null;

	public virtual string EnglishName => null;

	public virtual int GeoId => 0;

	public virtual bool IsMetric => false;

	public virtual string ISOCurrencySymbol => null;

	public virtual string NativeName => null;

	[MonoTODO]
	public virtual string CurrencyNativeName => null;

	public virtual string Name => null;

	public virtual string ThreeLetterISORegionName => null;

	public virtual string ThreeLetterWindowsRegionName => null;

	public virtual string TwoLetterISORegionName => null;

	public RegionInfo(int culture)
	{
	}

	public RegionInfo(string name)
	{
	}

	private bool GetByTerritory(CultureInfo ci)
	{
		return false;
	}

	private bool construct_internal_region_from_name(string name)
	{
		return false;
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
}

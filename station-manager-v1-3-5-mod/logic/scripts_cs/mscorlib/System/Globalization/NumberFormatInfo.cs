namespace System.Globalization;

[Serializable]
public sealed class NumberFormatInfo : ICloneable, IFormatProvider
{
	private bool isReadOnly;

	private string decimalFormats;

	private string currencyFormats;

	private string percentFormats;

	private string digitPattern;

	private string zeroPattern;

	private int currencyDecimalDigits;

	private string currencyDecimalSeparator;

	private string currencyGroupSeparator;

	private int[] currencyGroupSizes;

	private int currencyNegativePattern;

	private int currencyPositivePattern;

	private string currencySymbol;

	private string nanSymbol;

	private string negativeInfinitySymbol;

	private string negativeSign;

	private int numberDecimalDigits;

	private string numberDecimalSeparator;

	private string numberGroupSeparator;

	private int[] numberGroupSizes;

	private int numberNegativePattern;

	private int percentDecimalDigits;

	private string percentDecimalSeparator;

	private string percentGroupSeparator;

	private int[] percentGroupSizes;

	private int percentNegativePattern;

	private int percentPositivePattern;

	private string percentSymbol;

	private string perMilleSymbol;

	private string positiveInfinitySymbol;

	private string positiveSign;

	private string ansiCurrencySymbol;

	private int m_dataItem;

	private bool m_useUserOverride;

	private bool validForParseAsNumber;

	private bool validForParseAsCurrency;

	private string[] nativeDigits;

	private int digitSubstitution;

	private static readonly string[] invariantNativeDigits;

	public int CurrencyDecimalDigits => 0;

	public string CurrencyDecimalSeparator => null;

	public string CurrencyGroupSeparator => null;

	internal int[] RawCurrencyGroupSizes => null;

	public int CurrencyNegativePattern => 0;

	public int CurrencyPositivePattern => 0;

	public string CurrencySymbol => null;

	public static NumberFormatInfo CurrentInfo => null;

	public static NumberFormatInfo InvariantInfo => null;

	public string NaNSymbol => null;

	public string NegativeInfinitySymbol => null;

	public string NegativeSign => null;

	public int NumberDecimalDigits => 0;

	public string NumberDecimalSeparator => null;

	public string NumberGroupSeparator => null;

	internal int[] RawNumberGroupSizes => null;

	public int NumberNegativePattern
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int PercentDecimalDigits => 0;

	public string PercentDecimalSeparator => null;

	public string PercentGroupSeparator => null;

	internal int[] RawPercentGroupSizes => null;

	public int PercentNegativePattern => 0;

	public int PercentPositivePattern => 0;

	public string PercentSymbol => null;

	public string PerMilleSymbol => null;

	public string PositiveInfinitySymbol => null;

	public string PositiveSign => null;

	internal NumberFormatInfo(int lcid, bool read_only)
	{
	}

	internal NumberFormatInfo(bool read_only)
	{
	}

	public NumberFormatInfo()
	{
	}

	public object GetFormat(Type formatType)
	{
		return null;
	}

	public object Clone()
	{
		return null;
	}

	public static NumberFormatInfo GetInstance(IFormatProvider formatProvider)
	{
		return null;
	}
}

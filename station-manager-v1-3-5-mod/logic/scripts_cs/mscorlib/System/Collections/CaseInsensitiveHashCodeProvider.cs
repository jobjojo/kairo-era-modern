using System.Globalization;

namespace System.Collections;

[Serializable]
[Obsolete]
public class CaseInsensitiveHashCodeProvider : IHashCodeProvider
{
	private static readonly CaseInsensitiveHashCodeProvider singletonInvariant;

	private static readonly object sync;

	private TextInfo m_text;

	public static CaseInsensitiveHashCodeProvider DefaultInvariant => null;

	public CaseInsensitiveHashCodeProvider()
	{
	}

	public CaseInsensitiveHashCodeProvider(CultureInfo culture)
	{
	}

	private static bool AreEqual(CultureInfo a, CultureInfo b)
	{
		return false;
	}

	private static bool AreEqual(TextInfo info, CultureInfo culture)
	{
		return false;
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}
}

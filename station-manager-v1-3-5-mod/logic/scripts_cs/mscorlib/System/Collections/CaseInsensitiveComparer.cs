using System.Globalization;

namespace System.Collections;

[Serializable]
public class CaseInsensitiveComparer : IComparer
{
	private static CaseInsensitiveComparer defaultComparer;

	private static CaseInsensitiveComparer defaultInvariantComparer;

	private CultureInfo culture;

	public static CaseInsensitiveComparer DefaultInvariant => null;

	public CaseInsensitiveComparer()
	{
	}

	private CaseInsensitiveComparer(bool invariant)
	{
	}

	public int Compare(object a, object b)
	{
		return 0;
	}
}

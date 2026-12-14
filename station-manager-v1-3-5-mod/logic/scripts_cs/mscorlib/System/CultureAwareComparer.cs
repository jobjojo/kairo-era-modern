using System.Globalization;

namespace System;

[Serializable]
internal sealed class CultureAwareComparer : StringComparer
{
	private readonly bool _ignoreCase;

	private readonly CompareInfo _compareInfo;

	public CultureAwareComparer(CultureInfo ci, bool ignore_case)
	{
	}

	public override int Compare(string x, string y)
	{
		return 0;
	}

	public override bool Equals(string x, string y)
	{
		return false;
	}

	public override int GetHashCode(string s)
	{
		return 0;
	}
}

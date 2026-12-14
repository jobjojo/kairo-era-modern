namespace System;

[Serializable]
internal sealed class OrdinalComparer : StringComparer
{
	private readonly bool _ignoreCase;

	public OrdinalComparer(bool ignoreCase)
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

using System.Collections;
using System.Collections.Generic;

namespace System;

[Serializable]
public abstract class StringComparer : IComparer<string>, IEqualityComparer<string>, IComparer, IEqualityComparer
{
	private static StringComparer invariantCultureIgnoreCase;

	private static StringComparer invariantCulture;

	private static StringComparer ordinalIgnoreCase;

	private static StringComparer ordinal;

	public static StringComparer InvariantCultureIgnoreCase => null;

	public static StringComparer OrdinalIgnoreCase => null;

	public int Compare(object x, object y)
	{
		return 0;
	}

	public new bool Equals(object x, object y)
	{
		return false;
	}

	public int GetHashCode(object obj)
	{
		return 0;
	}

	public abstract int Compare(string x, string y);

	public abstract bool Equals(string x, string y);

	public abstract int GetHashCode(string obj);
}

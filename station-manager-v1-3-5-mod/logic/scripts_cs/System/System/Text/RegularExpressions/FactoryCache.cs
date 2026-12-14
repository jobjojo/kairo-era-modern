using System.Collections;

namespace System.Text.RegularExpressions;

internal class FactoryCache
{
	private class Key
	{
		public string pattern;

		public RegexOptions options;

		public Key(string pattern, RegexOptions options)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object o)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}
	}

	private int capacity;

	private Hashtable factories;

	private MRUList mru_list;

	public FactoryCache(int capacity)
	{
	}

	public void Add(string pattern, RegexOptions options, IMachineFactory factory)
	{
	}

	private void Cleanup()
	{
	}

	public IMachineFactory Lookup(string pattern, RegexOptions options)
	{
		return null;
	}
}

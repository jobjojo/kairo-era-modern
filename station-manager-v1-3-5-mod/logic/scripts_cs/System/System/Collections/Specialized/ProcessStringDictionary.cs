namespace System.Collections.Specialized;

internal class ProcessStringDictionary : StringDictionary, IEnumerable
{
	private Hashtable table;

	public override int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public override string get_Item(string key)
	{
		return null;
	}

	public override ICollection Keys => null;

	public override ICollection Values => null;

	public override void Add(string key, string value)
	{
	}

	public override IEnumerator GetEnumerator()
	{
		return null;
	}
}

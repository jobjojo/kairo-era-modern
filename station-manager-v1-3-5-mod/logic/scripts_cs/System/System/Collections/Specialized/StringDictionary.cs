namespace System.Collections.Specialized;

[Serializable]
public class StringDictionary : IEnumerable
{
	private Hashtable contents;

	public virtual int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public virtual string get_Item(string key)
	{
		return null;
	}

	public virtual ICollection Keys => null;

	public virtual ICollection Values => null;

	public virtual void Add(string key, string value)
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}
}

namespace System.Collections.Specialized;

[Serializable]
public class HybridDictionary : ICollection, IDictionary, IEnumerable
{
	private bool caseInsensitive;

	private Hashtable hashtable;

	private ListDictionary list;

	private IDictionary inner => null;

	public int Count => 0;

	public bool IsSynchronized => false;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	public ICollection Keys => null;

	public object SyncRoot => null;

	public HybridDictionary()
	{
	}

	public HybridDictionary(int initialSize, bool caseInsensitive)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public void Add(object key, object value)
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public void Remove(object key)
	{
	}

	private void Switch()
	{
	}
}

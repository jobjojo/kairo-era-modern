namespace System.Collections.Specialized;

[Serializable]
public class ListDictionary : ICollection, IDictionary, IEnumerable
{
	[Serializable]
	private class DictionaryNode
	{
		public object key;

		public object value;

		public DictionaryNode next;

		public DictionaryNode(object key, object value, DictionaryNode next)
		{
		}
	}

	private class DictionaryNodeEnumerator : IEnumerator, IDictionaryEnumerator
	{
		private ListDictionary dict;

		private bool isAtStart;

		private DictionaryNode current;

		private int version;

		public object Current => null;

		private DictionaryNode DictionaryNode => null;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public DictionaryNodeEnumerator(ListDictionary dict)
		{
		}

		private void FailFast()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private class DictionaryNodeCollection : ICollection, IEnumerable
	{
		private class DictionaryNodeCollectionEnumerator : IEnumerator
		{
			private IDictionaryEnumerator inner;

			private bool isKeyList;

			public object Current => null;

			public DictionaryNodeCollectionEnumerator(IDictionaryEnumerator inner, bool isKeyList)
			{
			}

			public bool MoveNext()
			{
				return false;
			}

			public void Reset()
			{
			}
		}

		private ListDictionary dict;

		private bool isKeyList;

		public int Count => 0;

		public bool IsSynchronized => false;

		public object SyncRoot => null;

		public DictionaryNodeCollection(ListDictionary dict, bool isKeyList)
		{
		}

		public void CopyTo(Array array, int index)
		{
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	private int count;

	private int version;

	private DictionaryNode head;

	private IComparer comparer;

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public object get_Item(object key)
	{
		return null;
	}

	public void set_Item(object key, object value)
	{
	}

	public ICollection Keys => null;

	public ListDictionary()
	{
	}

	public ListDictionary(IComparer comparer)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	private DictionaryNode FindEntry(object key)
	{
		return null;
	}

	private DictionaryNode FindEntry(object key, out DictionaryNode prev)
	{
		prev = null;
		return null;
	}

	private void AddImpl(object key, object value, DictionaryNode prev)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public void Add(object key, object value)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public void Remove(object key)
	{
	}
}

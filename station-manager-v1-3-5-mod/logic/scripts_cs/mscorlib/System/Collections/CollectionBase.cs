namespace System.Collections;

[Serializable]
public abstract class CollectionBase : IEnumerable, ICollection, IList
{
	private ArrayList list;

	object ICollection.SyncRoot => null;

	bool ICollection.IsSynchronized => false;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	public int Count => 0;

	protected ArrayList InnerList => null;

	protected IList List => null;

	void ICollection.CopyTo(Array array, int index)
	{
	}

	int IList.Add(object value)
	{
		return 0;
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	public void Clear()
	{
	}

	public void RemoveAt(int index)
	{
	}

	protected virtual void OnClear()
	{
	}

	protected virtual void OnClearComplete()
	{
	}

	protected virtual void OnInsert(int index, object value)
	{
	}

	protected virtual void OnInsertComplete(int index, object value)
	{
	}

	protected virtual void OnRemove(int index, object value)
	{
	}

	protected virtual void OnRemoveComplete(int index, object value)
	{
	}

	protected virtual void OnSet(int index, object oldValue, object newValue)
	{
	}

	protected virtual void OnSetComplete(int index, object oldValue, object newValue)
	{
	}

	protected virtual void OnValidate(object value)
	{
	}
}

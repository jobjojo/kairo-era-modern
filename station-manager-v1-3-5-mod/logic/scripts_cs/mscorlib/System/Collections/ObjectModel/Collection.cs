using System.Collections.Generic;

namespace System.Collections.ObjectModel;

[Serializable]
public class Collection<T> : IEnumerable, ICollection, IList, ICollection<T>, IList<T>, IEnumerable<T>
{
	private IList<T> list;

	private object syncRoot;

	bool ICollection<T>.IsReadOnly => false;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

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

	// C# has no syntax for parameterized property 'Item'.
	public T get_Item(int index)
	{
		return default;
	}

	public void set_Item(int index, T value)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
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

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	protected virtual void ClearItems()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int index)
	{
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	protected virtual void InsertItem(int index, T item)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void RemoveAt(int index)
	{
	}

	protected virtual void RemoveItem(int index)
	{
	}

	protected virtual void SetItem(int index, T item)
	{
	}

	internal static bool IsValidItem(object item)
	{
		return false;
	}

	internal static T ConvertItem(object item)
	{
		return default;
	}

	internal static void CheckWritable(IList<T> list)
	{
	}

	internal static bool IsSynchronized(IList<T> list)
	{
		return false;
	}

	internal static bool IsFixedSize(IList<T> list)
	{
		return false;
	}
}

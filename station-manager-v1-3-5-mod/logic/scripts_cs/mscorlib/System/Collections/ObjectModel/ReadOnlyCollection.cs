using System.Collections.Generic;

namespace System.Collections.ObjectModel;

[Serializable]
public class ReadOnlyCollection<T> : IEnumerable, ICollection, IList, ICollection<T>, IList<T>, IEnumerable<T>
{
	private IList<T> list;

	// C# has no syntax for parameterized property 'System.Collections.Generic.IList<T>.Item'.
	T IList<T>.get_Item(int index)
	{
		return default;
	}

	void IList<T>.set_Item(int index, T value)
	{
	}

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

	public ReadOnlyCollection(IList<T> list)
	{
	}

	void ICollection<T>.Add(T item)
	{
	}

	void ICollection<T>.Clear()
	{
	}

	void IList<T>.Insert(int index, T item)
	{
	}

	bool ICollection<T>.Remove(T item)
	{
		return false;
	}

	void IList<T>.RemoveAt(int index)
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

	void IList.Clear()
	{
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

	void IList.RemoveAt(int index)
	{
	}

	public bool Contains(T value)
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

	public int IndexOf(T value)
	{
		return 0;
	}
}

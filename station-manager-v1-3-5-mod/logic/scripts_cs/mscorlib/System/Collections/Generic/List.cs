using System.Collections.ObjectModel;

namespace System.Collections.Generic;

[Serializable]
public class List<T> : IEnumerable, ICollection, IList, ICollection<T>, IEnumerable<T>, IList<T>
{
	[Serializable]
	public struct Enumerator : IEnumerator, IDisposable, IEnumerator<T>
	{
		private List<T> l = null;

		private int next = 0;

		private int ver = 0;

		private T current = default;

		object IEnumerator.Current => null;

		public T Current => default;

		internal Enumerator(List<T> l)
		{
		}

		void IEnumerator.Reset()
		{
		}

		public void Dispose()
		{
		}

		private void VerifyState()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	private const int DefaultCapacity = 4;

	private T[] _items;

	private int _size;

	private int _version;

	private static readonly T[] EmptyArray;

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

	public int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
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

	public List()
	{
	}

	public List(IEnumerable<T> collection)
	{
	}

	public List(int capacity)
	{
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	int IList.Add(object item)
	{
		return 0;
	}

	bool IList.Contains(object item)
	{
		return false;
	}

	int IList.IndexOf(object item)
	{
		return 0;
	}

	void IList.Insert(int index, object item)
	{
	}

	void IList.Remove(object item)
	{
	}

	public void Add(T item)
	{
	}

	private void GrowIfNeeded(int newCount)
	{
	}

	private void CheckRange(int idx, int count)
	{
	}

	private void AddCollection(ICollection<T> collection)
	{
	}

	private void AddEnumerable(IEnumerable<T> enumerable)
	{
	}

	public void AddRange(IEnumerable<T> collection)
	{
	}

	public ReadOnlyCollection<T> AsReadOnly()
	{
		return null;
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array)
	{
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public T Find(Predicate<T> match)
	{
		return default;
	}

	private static void CheckMatch(Predicate<T> match)
	{
	}

	private int GetIndex(int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public int IndexOf(T item, int index)
	{
		return 0;
	}

	private void Shift(int start, int delta)
	{
	}

	private void CheckIndex(int index)
	{
	}

	public void Insert(int index, T item)
	{
	}

	private void CheckCollection(IEnumerable<T> collection)
	{
	}

	public void InsertRange(int index, IEnumerable<T> collection)
	{
	}

	private void InsertCollection(int index, ICollection<T> collection)
	{
	}

	private void InsertEnumeration(int index, IEnumerable<T> enumerable)
	{
	}

	public int LastIndexOf(T item)
	{
		return 0;
	}

	public int LastIndexOf(T item, int index)
	{
		return 0;
	}

	public bool Remove(T item)
	{
		return false;
	}

	public int RemoveAll(Predicate<T> match)
	{
		return 0;
	}

	public void RemoveAt(int index)
	{
	}

	public void RemoveRange(int index, int count)
	{
	}

	public void Reverse()
	{
	}

	public void Sort()
	{
	}

	public void Sort(Comparison<T> comparison)
	{
	}

	public T[] ToArray()
	{
		return null;
	}

	public void TrimExcess()
	{
	}
}

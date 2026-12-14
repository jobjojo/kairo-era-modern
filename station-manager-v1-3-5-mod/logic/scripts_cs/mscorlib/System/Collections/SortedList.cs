using System.Runtime.InteropServices;

namespace System.Collections;

[Serializable]
public class SortedList : IEnumerable, ICloneable, ICollection, IDictionary
{
	[Serializable]
	[StructLayout((LayoutKind)0, Size = 8)]
	internal struct Slot
	{
		internal object key;

		internal object value;
	}

	private enum EnumeratorMode
	{
		KEY_MODE = 0,
		VALUE_MODE = 1,
		ENTRY_MODE = 2
	}

	private sealed class Enumerator : IEnumerator, ICloneable, IDictionaryEnumerator
	{
		private SortedList host;

		private int stamp;

		private int pos;

		private int size;

		private EnumeratorMode mode;

		private object currentKey;

		private object currentValue;

		private bool invalid;

		private static readonly string xstr;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public object Current => null;

		public Enumerator(SortedList host, EnumeratorMode mode)
		{
		}

		public void Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public object Clone()
		{
			return null;
		}
	}

	[Serializable]
	private class ListKeys : IEnumerable, ICollection, IList
	{
		private SortedList host;

		public virtual int Count => 0;

		public virtual bool IsSynchronized => false;

		public virtual object SyncRoot => null;

		public virtual bool IsFixedSize => false;

		public virtual bool IsReadOnly => false;

		// C# has no syntax for parameterized property 'Item'.
		public virtual object get_Item(int index)
		{
			return null;
		}

		public virtual void set_Item(int index, object value)
		{
		}

		public ListKeys(SortedList host)
		{
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual int Add(object value)
		{
			return 0;
		}

		public virtual void Clear()
		{
		}

		public virtual bool Contains(object key)
		{
			return false;
		}

		public virtual int IndexOf(object key)
		{
			return 0;
		}

		public virtual void Insert(int index, object value)
		{
		}

		public virtual void Remove(object value)
		{
		}

		public virtual void RemoveAt(int index)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	private static readonly int INITIAL_SIZE;

	private int inUse;

	private int modificationCount;

	private Slot[] table;

	private IComparer comparer;

	private int defaultCapacity;

	public virtual int Count => 0;

	public virtual bool IsSynchronized => false;

	public virtual object SyncRoot => null;

	public virtual bool IsFixedSize => false;

	public virtual bool IsReadOnly => false;

	public virtual ICollection Keys => null;

	// C# has no syntax for parameterized property 'Item'.
	public virtual object get_Item(object key)
	{
		return null;
	}

	public virtual void set_Item(object key, object value)
	{
	}

	public virtual int Capacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public SortedList()
	{
	}

	public SortedList(int initialCapacity)
	{
	}

	public SortedList(IComparer comparer, int capacity)
	{
	}

	public SortedList(IDictionary d, IComparer comparer)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual void Add(object key, object value)
	{
	}

	public virtual bool Contains(object key)
	{
		return false;
	}

	public virtual IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual void Remove(object key)
	{
	}

	public virtual void CopyTo(Array array, int arrayIndex)
	{
	}

	public virtual object Clone()
	{
		return null;
	}

	public virtual void RemoveAt(int index)
	{
	}

	public virtual int IndexOfKey(object key)
	{
		return 0;
	}

	public virtual bool ContainsKey(object key)
	{
		return false;
	}

	public virtual object GetByIndex(int index)
	{
		return null;
	}

	public virtual object GetKey(int index)
	{
		return null;
	}

	private void EnsureCapacity(int n, int free)
	{
	}

	private void PutImpl(object key, object value, bool overwrite)
	{
	}

	private object GetImpl(object key)
	{
		return null;
	}

	private void InitTable(int capacity, bool forceSize)
	{
	}

	private void CopyToArray(Array arr, int i, EnumeratorMode mode)
	{
	}

	private int Find(object key)
	{
		return 0;
	}
}

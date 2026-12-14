namespace System.Collections;

[Serializable]
public class ArrayList : IEnumerable, ICloneable, ICollection, IList
{
	private sealed class SimpleEnumerator : IEnumerator, ICloneable
	{
		private ArrayList list;

		private int index;

		private int version;

		private object currentElement;

		private static object endFlag;

		public object Current => null;

		public SimpleEnumerator(ArrayList list)
		{
		}

		public object Clone()
		{
			return null;
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	[Serializable]
	private class ArrayListWrapper : ArrayList
	{
		protected ArrayList m_InnerArrayList;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(int index)
		{
			return null;
		}

		public override void set_Item(int index, object value)
		{
		}

		public override int Count => 0;

		public override int Capacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override bool IsFixedSize => false;

		public override bool IsReadOnly => false;

		public override bool IsSynchronized => false;

		public override object SyncRoot => null;

		public ArrayListWrapper(ArrayList innerArrayList)
		{
		}

		public override int Add(object value)
		{
			return 0;
		}

		public override void Clear()
		{
		}

		public override bool Contains(object value)
		{
			return false;
		}

		public override int IndexOf(object value)
		{
			return 0;
		}

		public override int IndexOf(object value, int startIndex)
		{
			return 0;
		}

		public override int IndexOf(object value, int startIndex, int count)
		{
			return 0;
		}

		public override void Insert(int index, object value)
		{
		}

		public override void InsertRange(int index, ICollection c)
		{
		}

		public override void Remove(object value)
		{
		}

		public override void RemoveAt(int index)
		{
		}

		public override void CopyTo(Array array)
		{
		}

		public override void CopyTo(Array array, int index)
		{
		}

		public override void CopyTo(int index, Array array, int arrayIndex, int count)
		{
		}

		public override IEnumerator GetEnumerator()
		{
			return null;
		}

		public override void AddRange(ICollection c)
		{
		}

		public override object Clone()
		{
			return null;
		}

		public override void Sort()
		{
		}

		public override void Sort(IComparer comparer)
		{
		}

		public override object[] ToArray()
		{
			return null;
		}

		public override Array ToArray(Type elementType)
		{
			return null;
		}
	}

	[Serializable]
	private sealed class SynchronizedArrayListWrapper : ArrayListWrapper
	{
		private object m_SyncRoot;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(int index)
		{
			return null;
		}

		public override void set_Item(int index, object value)
		{
		}

		public override int Count => 0;

		public override int Capacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override bool IsFixedSize => false;

		public override bool IsReadOnly => false;

		public override bool IsSynchronized => false;

		public override object SyncRoot => null;

		internal SynchronizedArrayListWrapper(ArrayList innerArrayList)
		{
		}

		public override int Add(object value)
		{
			return 0;
		}

		public override void Clear()
		{
		}

		public override bool Contains(object value)
		{
			return false;
		}

		public override int IndexOf(object value)
		{
			return 0;
		}

		public override int IndexOf(object value, int startIndex)
		{
			return 0;
		}

		public override int IndexOf(object value, int startIndex, int count)
		{
			return 0;
		}

		public override void Insert(int index, object value)
		{
		}

		public override void InsertRange(int index, ICollection c)
		{
		}

		public override void Remove(object value)
		{
		}

		public override void RemoveAt(int index)
		{
		}

		public override void CopyTo(Array array)
		{
		}

		public override void CopyTo(Array array, int index)
		{
		}

		public override void CopyTo(int index, Array array, int arrayIndex, int count)
		{
		}

		public override IEnumerator GetEnumerator()
		{
			return null;
		}

		public override void AddRange(ICollection c)
		{
		}

		public override object Clone()
		{
			return null;
		}

		public override void Sort()
		{
		}

		public override void Sort(IComparer comparer)
		{
		}

		public override object[] ToArray()
		{
			return null;
		}

		public override Array ToArray(Type elementType)
		{
			return null;
		}
	}

	[Serializable]
	private class FixedSizeArrayListWrapper : ArrayListWrapper
	{
		protected virtual string ErrorMessage => null;

		public override int Capacity
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public override bool IsFixedSize => false;

		public FixedSizeArrayListWrapper(ArrayList innerList)
		{
		}

		public override int Add(object value)
		{
			return 0;
		}

		public override void AddRange(ICollection c)
		{
		}

		public override void Clear()
		{
		}

		public override void Insert(int index, object value)
		{
		}

		public override void InsertRange(int index, ICollection c)
		{
		}

		public override void Remove(object value)
		{
		}

		public override void RemoveAt(int index)
		{
		}
	}

	[Serializable]
	private sealed class ReadOnlyArrayListWrapper : FixedSizeArrayListWrapper
	{
		protected override string ErrorMessage => null;

		public override bool IsReadOnly => false;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(int index)
		{
			return null;
		}

		public override void set_Item(int index, object value)
		{
		}

		public ReadOnlyArrayListWrapper(ArrayList innerArrayList)
		{
		}

		public override void Sort()
		{
		}

		public override void Sort(IComparer comparer)
		{
		}
	}

	private const int DefaultInitialCapacity = 4;

	private int _size;

	private object[] _items;

	private int _version;

	private static readonly object[] EmptyArray;

	// C# has no syntax for parameterized property 'Item'.
	public virtual object get_Item(int index)
	{
		return null;
	}

	public virtual void set_Item(int index, object value)
	{
	}

	public virtual int Count => 0;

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

	public virtual bool IsFixedSize => false;

	public virtual bool IsReadOnly => false;

	public virtual bool IsSynchronized => false;

	public virtual object SyncRoot => null;

	public ArrayList()
	{
	}

	public ArrayList(ICollection c)
	{
	}

	public ArrayList(int capacity)
	{
	}

	private ArrayList(object[] array, int index, int count)
	{
	}

	private void EnsureCapacity(int count)
	{
	}

	private void Shift(int index, int count)
	{
	}

	public virtual int Add(object value)
	{
		return 0;
	}

	public virtual void Clear()
	{
	}

	public virtual bool Contains(object item)
	{
		return false;
	}

	public virtual int IndexOf(object value)
	{
		return 0;
	}

	public virtual int IndexOf(object value, int startIndex)
	{
		return 0;
	}

	public virtual int IndexOf(object value, int startIndex, int count)
	{
		return 0;
	}

	public virtual void Insert(int index, object value)
	{
	}

	public virtual void InsertRange(int index, ICollection c)
	{
	}

	public virtual void Remove(object obj)
	{
	}

	public virtual void RemoveAt(int index)
	{
	}

	public virtual void CopyTo(Array array)
	{
	}

	public virtual void CopyTo(Array array, int arrayIndex)
	{
	}

	public virtual void CopyTo(int index, Array array, int arrayIndex, int count)
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual void AddRange(ICollection c)
	{
	}

	public virtual void Sort()
	{
	}

	public virtual void Sort(IComparer comparer)
	{
	}

	public virtual object[] ToArray()
	{
		return null;
	}

	public virtual Array ToArray(Type type)
	{
		return null;
	}

	public virtual object Clone()
	{
		return null;
	}

	internal static void ThrowNewArgumentOutOfRangeException(string name, object actual, string message)
	{
	}

	public static ArrayList Synchronized(ArrayList list)
	{
		return null;
	}

	public static ArrayList ReadOnly(ArrayList list)
	{
		return null;
	}
}

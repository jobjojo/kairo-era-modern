using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace System;

[Serializable]
public abstract class Array : IEnumerable, ICloneable, ICollection, IList
{
	internal struct InternalEnumerator<T> : IEnumerator, IDisposable, IEnumerator<T>
	{
		private Array array = null;

		private int idx = 0;

		object IEnumerator.Current => null;

		public T Current => default;

		internal InternalEnumerator(Array array)
		{
		}

		void IEnumerator.Reset()
		{
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			return false;
		}
	}

	internal class SimpleEnumerator : IEnumerator, ICloneable
	{
		private Array enumeratee;

		private int currentpos;

		private int length;

		public object Current => null;

		public SimpleEnumerator(Array arrayToEnumerate)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}

		public object Clone()
		{
			return null;
		}
	}

	private class ArrayReadOnlyList<T> : IEnumerable, IList<T>, ICollection<T>, IEnumerable<T>
	{
		private T[] array;

		// C# has no syntax for parameterized property 'Item'.
		public T get_Item(int index)
		{
			return default;
		}

		public void set_Item(int index, T value)
		{
		}

		public int Count => 0;

		public bool IsReadOnly => false;

		public ArrayReadOnlyList(T[] array)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void Add(T item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void CopyTo(T[] array, int index)
		{
		}

		[DebuggerHidden]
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

		public bool Remove(T item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		private static Exception ReadOnlyError()
		{
			return null;
		}
	}

	private delegate void Swapper(int i, int j);

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	int ICollection.Count => 0;

	public int Length => 0;

	public long LongLength => 0L;

	public int Rank => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	private Array()
	{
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

	internal int InternalArray__ICollection_get_Count()
	{
		return 0;
	}

	internal bool InternalArray__ICollection_get_IsReadOnly()
	{
		return false;
	}

	internal IEnumerator<T> InternalArray__IEnumerable_GetEnumerator<T>()
	{
		return null;
	}

	internal void InternalArray__ICollection_Clear()
	{
	}

	internal void InternalArray__ICollection_Add<T>(T item)
	{
	}

	internal bool InternalArray__ICollection_Remove<T>(T item)
	{
		return false;
	}

	internal bool InternalArray__ICollection_Contains<T>(T item)
	{
		return false;
	}

	internal void InternalArray__ICollection_CopyTo<T>(T[] array, int index)
	{
	}

	internal void InternalArray__Insert<T>(int index, T item)
	{
	}

	internal void InternalArray__RemoveAt(int index)
	{
	}

	internal int InternalArray__IndexOf<T>(T item)
	{
		return 0;
	}

	internal T InternalArray__get_Item<T>(int index)
	{
		return default;
	}

	internal void InternalArray__set_Item<T>(int index, T item)
	{
	}

	internal void GetGenericValueImpl<T>(int pos, out T value)
	{
		value = default;
	}

	internal void SetGenericValueImpl<T>(int pos, ref T value)
	{
	}

	private int GetRank()
	{
		return 0;
	}

	public int GetLength(int dimension)
	{
		return 0;
	}

	public long GetLongLength(int dimension)
	{
		return 0L;
	}

	public int GetLowerBound(int dimension)
	{
		return 0;
	}

	public object GetValue(params int[] indices)
	{
		return null;
	}

	public void SetValue(object value, params int[] indices)
	{
	}

	internal object GetValueImpl(int pos)
	{
		return null;
	}

	internal void SetValueImpl(object value, int pos)
	{
	}

	internal static bool FastCopy(Array source, int source_idx, Array dest, int dest_idx, int length)
	{
		return false;
	}

	internal static Array CreateInstanceImpl(Type elementType, int[] lengths, int[] bounds)
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	public int GetUpperBound(int dimension)
	{
		return 0;
	}

	public object GetValue(int index)
	{
		return null;
	}

	public object GetValue(int index1, int index2)
	{
		return null;
	}

	public object GetValue(int index1, int index2, int index3)
	{
		return null;
	}

	public object GetValue(long index)
	{
		return null;
	}

	public object GetValue(long index1, long index2)
	{
		return null;
	}

	public object GetValue(long index1, long index2, long index3)
	{
		return null;
	}

	public void SetValue(object value, long index)
	{
	}

	public void SetValue(object value, long index1, long index2)
	{
	}

	public void SetValue(object value, long index1, long index2, long index3)
	{
	}

	public void SetValue(object value, int index)
	{
	}

	public void SetValue(object value, int index1, int index2)
	{
	}

	public void SetValue(object value, int index1, int index2, int index3)
	{
	}

	public static Array CreateInstance(Type elementType, int length)
	{
		return null;
	}

	public static Array CreateInstance(Type elementType, int length1, int length2)
	{
		return null;
	}

	public static Array CreateInstance(Type elementType, int length1, int length2, int length3)
	{
		return null;
	}

	public static Array CreateInstance(Type elementType, params int[] lengths)
	{
		return null;
	}

	public static Array CreateInstance(Type elementType, int[] lengths, int[] lowerBounds)
	{
		return null;
	}

	private static int[] GetIntArray(long[] values)
	{
		return null;
	}

	public static Array CreateInstance(Type elementType, params long[] lengths)
	{
		return null;
	}

	public object GetValue(params long[] indices)
	{
		return null;
	}

	public void SetValue(object value, params long[] indices)
	{
	}

	public static int BinarySearch(Array array, object value)
	{
		return 0;
	}

	public static int BinarySearch(Array array, object value, IComparer comparer)
	{
		return 0;
	}

	public static int BinarySearch(Array array, int index, int length, object value)
	{
		return 0;
	}

	public static int BinarySearch(Array array, int index, int length, object value, IComparer comparer)
	{
		return 0;
	}

	private static int DoBinarySearch(Array array, int index, int length, object value, IComparer comparer)
	{
		return 0;
	}

	public static void Clear(Array array, int index, int length)
	{
	}

	private static void ClearInternal(Array a, int index, int count)
	{
	}

	public object Clone()
	{
		return null;
	}

	public static void Copy(Array sourceArray, Array destinationArray, int length)
	{
	}

	public static void Copy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length)
	{
	}

	public static void Copy(Array sourceArray, long sourceIndex, Array destinationArray, long destinationIndex, long length)
	{
	}

	public static void Copy(Array sourceArray, Array destinationArray, long length)
	{
	}

	public static int IndexOf(Array array, object value)
	{
		return 0;
	}

	public static int IndexOf(Array array, object value, int startIndex)
	{
		return 0;
	}

	public static int IndexOf(Array array, object value, int startIndex, int count)
	{
		return 0;
	}

	public void Initialize()
	{
	}

	public static int LastIndexOf(Array array, object value)
	{
		return 0;
	}

	public static int LastIndexOf(Array array, object value, int startIndex)
	{
		return 0;
	}

	public static int LastIndexOf(Array array, object value, int startIndex, int count)
	{
		return 0;
	}

	private static Swapper get_swapper(Array array)
	{
		return null;
	}

	private static Swapper get_swapper<T>(T[] array)
	{
		return null;
	}

	public static void Reverse(Array array)
	{
	}

	public static void Reverse(Array array, int index, int length)
	{
	}

	public static void Sort(Array array)
	{
	}

	public static void Sort(Array keys, Array items)
	{
	}

	public static void Sort(Array array, IComparer comparer)
	{
	}

	public static void Sort(Array array, int index, int length)
	{
	}

	public static void Sort(Array keys, Array items, IComparer comparer)
	{
	}

	public static void Sort(Array keys, Array items, int index, int length)
	{
	}

	public static void Sort(Array array, int index, int length, IComparer comparer)
	{
	}

	public static void Sort(Array keys, Array items, int index, int length, IComparer comparer)
	{
	}

	private void int_swapper(int i, int j)
	{
	}

	private void obj_swapper(int i, int j)
	{
	}

	private void slow_swapper(int i, int j)
	{
	}

	private void double_swapper(int i, int j)
	{
	}

	private static int new_gap(int gap)
	{
		return 0;
	}

	private static void combsort(double[] array, int start, int size, Swapper swap_items)
	{
	}

	private static void combsort(int[] array, int start, int size, Swapper swap_items)
	{
	}

	private static void combsort(char[] array, int start, int size, Swapper swap_items)
	{
	}

	private static void qsort(Array keys, Array items, int low0, int high0, IComparer comparer)
	{
	}

	private static void swap(Array keys, Array items, int i, int j)
	{
	}

	private static int compare(object value1, object value2, IComparer comparer)
	{
		return 0;
	}

	public static void Sort<T>(T[] array)
	{
	}

	public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items)
	{
	}

	public static void Sort<T>(T[] array, IComparer<T> comparer)
	{
	}

	public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, IComparer<TKey> comparer)
	{
	}

	public static void Sort<T>(T[] array, int index, int length)
	{
	}

	public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, int index, int length)
	{
	}

	public static void Sort<T>(T[] array, int index, int length, IComparer<T> comparer)
	{
	}

	public static void Sort<TKey, TValue>(TKey[] keys, TValue[] items, int index, int length, IComparer<TKey> comparer)
	{
	}

	public static void Sort<T>(T[] array, Comparison<T> comparison)
	{
	}

	internal static void Sort<T>(T[] array, int length, Comparison<T> comparison)
	{
	}

	private static void qsort<K, V>(K[] keys, V[] items, int low0, int high0, IComparer<K> comparer)
	{
	}

	private static int compare<T>(T value1, T value2, IComparer<T> comparer)
	{
		return 0;
	}

	private static void qsort<T>(T[] array, int low0, int high0, Comparison<T> comparison)
	{
	}

	private static void swap<K, V>(K[] keys, V[] items, int i, int j)
	{
	}

	private static void swap<T>(T[] array, int i, int j)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public void CopyTo(Array array, long index)
	{
	}

	public static void Resize<T>(ref T[] array, int newSize)
	{
	}

	internal static void Resize<T>(ref T[] array, int length, int newSize)
	{
	}

	public static bool TrueForAll<T>(T[] array, Predicate<T> match)
	{
		return false;
	}

	public static void ForEach<T>(T[] array, Action<T> action)
	{
	}

	public static TOutput[] ConvertAll<TInput, TOutput>(TInput[] array, Converter<TInput, TOutput> converter)
	{
		return null;
	}

	public static int FindLastIndex<T>(T[] array, Predicate<T> match)
	{
		return 0;
	}

	public static int FindLastIndex<T>(T[] array, int startIndex, Predicate<T> match)
	{
		return 0;
	}

	public static int FindLastIndex<T>(T[] array, int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public static int FindIndex<T>(T[] array, Predicate<T> match)
	{
		return 0;
	}

	public static int FindIndex<T>(T[] array, int startIndex, Predicate<T> match)
	{
		return 0;
	}

	public static int FindIndex<T>(T[] array, int startIndex, int count, Predicate<T> match)
	{
		return 0;
	}

	public static int BinarySearch<T>(T[] array, T value)
	{
		return 0;
	}

	public static int BinarySearch<T>(T[] array, T value, IComparer<T> comparer)
	{
		return 0;
	}

	public static int BinarySearch<T>(T[] array, int index, int length, T value)
	{
		return 0;
	}

	public static int BinarySearch<T>(T[] array, int index, int length, T value, IComparer<T> comparer)
	{
		return 0;
	}

	public static int IndexOf<T>(T[] array, T value)
	{
		return 0;
	}

	public static int IndexOf<T>(T[] array, T value, int startIndex)
	{
		return 0;
	}

	public static int IndexOf<T>(T[] array, T value, int startIndex, int count)
	{
		return 0;
	}

	public static int LastIndexOf<T>(T[] array, T value)
	{
		return 0;
	}

	public static int LastIndexOf<T>(T[] array, T value, int startIndex)
	{
		return 0;
	}

	public static int LastIndexOf<T>(T[] array, T value, int startIndex, int count)
	{
		return 0;
	}

	public static T[] FindAll<T>(T[] array, Predicate<T> match)
	{
		return null;
	}

	public static bool Exists<T>(T[] array, Predicate<T> match)
	{
		return false;
	}

	public static ReadOnlyCollection<T> AsReadOnly<T>(T[] array)
	{
		return null;
	}

	public static T Find<T>(T[] array, Predicate<T> match)
	{
		return default;
	}

	public static T FindLast<T>(T[] array, Predicate<T> match)
	{
		return default;
	}

	public static void ConstrainedCopy(Array sourceArray, int sourceIndex, Array destinationArray, int destinationIndex, int length)
	{
	}
}

using System.Runtime.Serialization;

namespace System.Collections.Generic;

[Serializable]
public class HashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable, ISerializable, IDeserializationCallback
{
	private struct Link
	{
		public int HashCode;

		public int Next;
	}

	[Serializable]
	public struct Enumerator : IEnumerator, IDisposable, IEnumerator<T>
	{
		private HashSet<T> hashset = null;

		private int next = 0;

		private int stamp = 0;

		private T current = default;

		object IEnumerator.Current => null;

		public T Current => default;

		internal Enumerator(HashSet<T> hashset)
		{
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Dispose()
		{
		}

		private void CheckState()
		{
		}
	}

	private static class PrimeHelper
	{
		private static readonly int[] primes_table;

		private static bool TestPrime(int x)
		{
			return false;
		}

		private static int CalcPrime(int x)
		{
			return 0;
		}

		public static int ToPrime(int x)
		{
			return 0;
		}
	}

	private const int INITIAL_SIZE = 10;

	private const float DEFAULT_LOAD_FACTOR = 0.9f;

	private const int NO_SLOT = -1;

	private const int HASH_FLAG = int.MinValue;

	private int[] table;

	private Link[] links;

	private T[] slots;

	private int touched;

	private int empty_slot;

	private int count;

	private int threshold;

	private IEqualityComparer<T> comparer;

	private SerializationInfo si;

	private int generation;

	bool ICollection<T>.IsReadOnly => false;

	public int Count => 0;

	public HashSet()
	{
	}

	public HashSet(IEnumerable<T> collection)
	{
	}

	public HashSet(IEnumerable<T> collection, IEqualityComparer<T> comparer)
	{
	}

	protected HashSet(SerializationInfo info, StreamingContext context)
	{
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	void ICollection<T>.CopyTo(T[] array, int index)
	{
	}

	void ICollection<T>.Add(T item)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	private void Init(int capacity, IEqualityComparer<T> comparer)
	{
	}

	private void InitArrays(int size)
	{
	}

	private bool SlotsContainsAt(int index, int hash, T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int index)
	{
	}

	public void CopyTo(T[] array, int index, int count)
	{
	}

	private void Resize()
	{
	}

	private int GetLinkHashCode(int index)
	{
		return 0;
	}

	private int GetItemHashCode(T item)
	{
		return 0;
	}

	public bool Add(T item)
	{
		return false;
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public bool Remove(T item)
	{
		return false;
	}

	public void UnionWith(IEnumerable<T> other)
	{
	}

	[System.MonoTODO]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	[System.MonoTODO]
	public virtual void OnDeserialization(object sender)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}
}

namespace System.Collections.Generic;

[Serializable]
public class Queue<T> : IEnumerable<T>, ICollection, IEnumerable
{
	[Serializable]
	public struct Enumerator : IEnumerator, IDisposable, IEnumerator<T>
	{
		private Queue<T> q = null;

		private int idx = 0;

		private int ver = 0;

		object IEnumerator.Current => null;

		public T Current => default;

		internal Enumerator(Queue<T> q)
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

	private T[] _array;

	private int _head;

	private int _tail;

	private int _size;

	private int _version;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	public int Count => 0;

	void ICollection.CopyTo(Array array, int idx)
	{
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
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

	public void CopyTo(T[] array, int idx)
	{
	}

	public T Dequeue()
	{
		return default;
	}

	public T Peek()
	{
		return default;
	}

	public void Enqueue(T item)
	{
	}

	private void SetCapacity(int new_size)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}
}

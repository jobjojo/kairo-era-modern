namespace System.Collections.Generic;

[Serializable]
public class Stack<T> : ICollection, IEnumerable, IEnumerable<T>
{
	[Serializable]
	public struct Enumerator : IEnumerator, IDisposable, IEnumerator<T>
	{
		private Stack<T> parent = null;

		private int idx = 0;

		private int _version = 0;

		object IEnumerator.Current => null;

		public T Current => default;

		internal Enumerator(Stack<T> t)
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

	private int _size;

	private int _version;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	public int Count => 0;

	void ICollection.CopyTo(Array dest, int idx)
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

	public T Peek()
	{
		return default;
	}

	public T Pop()
	{
		return default;
	}

	public void Push(T t)
	{
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}
}

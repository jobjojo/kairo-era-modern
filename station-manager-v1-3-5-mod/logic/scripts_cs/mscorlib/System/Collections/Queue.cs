namespace System.Collections;

[Serializable]
public class Queue : IEnumerable, ICloneable, ICollection
{
	[Serializable]
	private class QueueEnumerator : IEnumerator, ICloneable
	{
		private Queue queue;

		private int _version;

		private int current;

		public virtual object Current => null;

		internal QueueEnumerator(Queue q)
		{
		}

		public object Clone()
		{
			return null;
		}

		public virtual bool MoveNext()
		{
			return false;
		}

		public virtual void Reset()
		{
		}
	}

	private object[] _array;

	private int _head;

	private int _size;

	private int _tail;

	private int _growFactor;

	private int _version;

	public virtual int Count => 0;

	public virtual bool IsSynchronized => false;

	public virtual object SyncRoot => null;

	public Queue()
	{
	}

	public Queue(int capacity)
	{
	}

	public Queue(int capacity, float growFactor)
	{
	}

	public virtual void CopyTo(Array array, int index)
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual object Clone()
	{
		return null;
	}
}

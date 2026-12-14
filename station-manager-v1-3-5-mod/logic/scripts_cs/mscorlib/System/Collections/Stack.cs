namespace System.Collections;

[Serializable]
public class Stack : IEnumerable, ICloneable, ICollection
{
	private class Enumerator : IEnumerator, ICloneable
	{
		private Stack stack;

		private int modCount;

		private int current;

		public virtual object Current => null;

		internal Enumerator(Stack s)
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

	private object[] contents;

	private int current;

	private int count;

	private int capacity;

	private int modCount;

	public virtual int Count => 0;

	public virtual bool IsSynchronized => false;

	public virtual object SyncRoot => null;

	public Stack()
	{
	}

	public Stack(ICollection col)
	{
	}

	public Stack(int initialCapacity)
	{
	}

	private void Resize(int ncapacity)
	{
	}

	public virtual void Clear()
	{
	}

	public virtual object Clone()
	{
		return null;
	}

	public virtual void CopyTo(Array array, int index)
	{
	}

	public virtual IEnumerator GetEnumerator()
	{
		return null;
	}

	public virtual object Peek()
	{
		return null;
	}

	public virtual object Pop()
	{
		return null;
	}

	public virtual void Push(object obj)
	{
	}
}

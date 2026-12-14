namespace System.Collections;

[Serializable]
public sealed class BitArray : IEnumerable, ICloneable, ICollection
{
	[Serializable]
	private class BitArrayEnumerator : IEnumerator, ICloneable
	{
		private BitArray _bitArray;

		private bool _current;

		private int _index;

		private int _version;

		public object Current => null;

		public BitArrayEnumerator(BitArray ba)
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

		private void checkVersion()
		{
		}
	}

	private int[] m_array;

	private int m_length;

	private int _version;

	public int Count => 0;

	public bool IsSynchronized => false;

	// C# has no syntax for parameterized property 'Item'.
	public bool get_Item(int index)
	{
		return false;
	}

	public void set_Item(int index, bool value)
	{
	}

	public int Length => 0;

	public object SyncRoot => null;

	public BitArray(BitArray bits)
	{
	}

	public BitArray(int length)
	{
	}

	private byte getByte(int byteIndex)
	{
		return 0;
	}

	public object Clone()
	{
		return null;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public bool Get(int index)
	{
		return false;
	}

	public void Set(int index, bool value)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}
}

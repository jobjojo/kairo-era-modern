using System.Collections;

namespace System.Text.RegularExpressions;

internal class IntervalCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private IList list;

		private int ptr;

		public object Current => null;

		public Enumerator(IList list)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public delegate double CostDelegate(Interval i);

	private ArrayList intervals;

	// C# has no syntax for parameterized property 'Item'.
	public Interval get_Item(int i)
	{
		return default;
	}

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	public void Add(Interval i)
	{
	}

	public void Normalize()
	{
	}

	public IntervalCollection GetMetaCollection(CostDelegate cost_del)
	{
		return null;
	}

	private void Optimize(int begin, int end, IntervalCollection meta, CostDelegate cost_del)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}
}

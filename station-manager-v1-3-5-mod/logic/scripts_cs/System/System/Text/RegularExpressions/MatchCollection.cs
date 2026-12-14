using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class MatchCollection : ICollection, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private int index;

		private MatchCollection coll;

		object IEnumerator.Current => null;

		internal Enumerator(MatchCollection coll)
		{
		}

		void IEnumerator.Reset()
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}
	}

	private Match current;

	private ArrayList list;

	public int Count => 0;

	public bool IsSynchronized => false;

	// C# has no syntax for parameterized property 'Item'.
	public virtual Match get_Item(int i)
	{
		return null;
	}

	public object SyncRoot => null;

	private ICollection FullList => null;

	internal MatchCollection(Match start)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	private bool TryToGet(int i)
	{
		return false;
	}
}

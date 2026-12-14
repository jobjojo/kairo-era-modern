using System.Collections.Generic;

namespace System.Linq;

internal class SortSequenceContext<TElement, TKey> : SortContext<TElement>
{
	private Func<TElement, TKey> selector;

	private IComparer<TKey> comparer;

	private TKey[] keys;

	public SortSequenceContext(Func<TElement, TKey> selector, IComparer<TKey> comparer, SortDirection direction, SortContext<TElement> child_context)
		: base(SortDirection.Ascending, (SortContext<TElement>)null)
	{
	}

	public override void Initialize(TElement[] elements)
	{
	}

	public override int Compare(int first_index, int second_index)
	{
		return 0;
	}
}

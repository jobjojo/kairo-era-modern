using System.Collections.Generic;

namespace System.Linq;

internal class OrderedSequence<TElement, TKey> : OrderedEnumerable<TElement>
{
	private OrderedEnumerable<TElement> parent;

	private Func<TElement, TKey> selector;

	private IComparer<TKey> comparer;

	private SortDirection direction;

	internal OrderedSequence(IEnumerable<TElement> source, Func<TElement, TKey> key_selector, IComparer<TKey> comparer, SortDirection direction)
		: base((IEnumerable<TElement>)null)
	{
	}

	public override SortContext<TElement> CreateContext(SortContext<TElement> current)
	{
		return null;
	}

	protected override IEnumerable<TElement> Sort(IEnumerable<TElement> source)
	{
		return null;
	}
}

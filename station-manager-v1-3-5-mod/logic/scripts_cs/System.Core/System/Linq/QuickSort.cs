using System.Collections.Generic;
using System.Diagnostics;

namespace System.Linq;

internal class QuickSort<TElement>
{
	private TElement[] elements;

	private int[] indexes;

	private SortContext<TElement> context;

	private QuickSort(IEnumerable<TElement> source, SortContext<TElement> context)
	{
	}

	private static int[] CreateIndexes(int length)
	{
		return null;
	}

	private void PerformSort()
	{
	}

	private int CompareItems(int first_index, int second_index)
	{
		return 0;
	}

	private int MedianOfThree(int left, int right)
	{
		return 0;
	}

	private void Sort(int left, int right)
	{
	}

	private void InsertionSort(int left, int right)
	{
	}

	private void Swap(int left, int right)
	{
	}

	[DebuggerHidden]
	public static IEnumerable<TElement> Sort(IEnumerable<TElement> source, SortContext<TElement> context)
	{
		return null;
	}
}

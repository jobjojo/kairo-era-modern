using System.Collections.Generic;
using System.Diagnostics;

namespace System.Linq;

public static class Enumerable
{
	private enum Fallback
	{
		Default = 0,
		Throw = 1
	}

	private class Function<T>
	{
		public static readonly Func<T, T> Identity;
	}

	public static TSource Aggregate<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, TSource> func)
	{
		return default;
	}

	public static bool Any<TSource>(this IEnumerable<TSource> source)
	{
		return false;
	}

	public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TSource> CreateConcatIterator<TSource>(IEnumerable<TSource> first, IEnumerable<TSource> second)
	{
		return null;
	}

	public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
	{
		return false;
	}

	public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
	{
		return false;
	}

	public static int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> selector)
	{
		return 0;
	}

	private static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index, Fallback fallback)
	{
		return default;
	}

	public static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
	{
		return default;
	}

	private static TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate, Fallback fallback)
	{
		return default;
	}

	public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source)
	{
		return default;
	}

	public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		return default;
	}

	public static TSource Last<TSource>(this IEnumerable<TSource> source)
	{
		return default;
	}

	public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
	{
		return null;
	}

	public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
	{
		return null;
	}

	public static IEnumerable<TResult> Repeat<TResult>(TResult element, int count)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TResult> CreateRepeatIterator<TResult>(TResult element, int count)
	{
		return null;
	}

	public static IEnumerable<TSource> Reverse<TSource>(this IEnumerable<TSource> source)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TSource> CreateReverseIterator<TSource>(IEnumerable<TSource> source)
	{
		return null;
	}

	public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TResult> CreateSelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, TResult> selector)
	{
		return null;
	}

	public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TResult> CreateSelectIterator<TSource, TResult>(IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
	{
		return null;
	}

	public static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TSource> CreateTakeIterator<TSource>(IEnumerable<TSource> source, int count)
	{
		return null;
	}

	public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TSource> CreateTakeWhileIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		return null;
	}

	public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
	{
		return null;
	}

	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
	{
		return null;
	}

	public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
	{
		return null;
	}

	public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
	{
		return null;
	}

	public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
	{
		return null;
	}

	public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
	{
		return null;
	}

	public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
	{
		return false;
	}

	public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
	{
		return false;
	}

	public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		return null;
	}

	[DebuggerHidden]
	private static IEnumerable<TSource> CreateWhereIterator<TSource>(IEnumerable<TSource> source, Func<TSource, bool> predicate)
	{
		return null;
	}
}

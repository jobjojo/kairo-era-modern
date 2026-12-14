namespace System.Collections.Generic;

[Serializable]
public abstract class Comparer<T> : IComparer<T>, IComparer
{
	private sealed class DefaultComparer : Comparer<T>
	{
		public override int Compare(T x, T y)
		{
			return 0;
		}
	}

	private static readonly Comparer<T> _default;

	public static Comparer<T> Default => null;

	static Comparer()
	{
	}

	int IComparer.Compare(object x, object y)
	{
		return 0;
	}

	public abstract int Compare(T x, T y);
}

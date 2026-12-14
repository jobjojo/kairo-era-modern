namespace System.Collections.Generic;

[Serializable]
public abstract class EqualityComparer<T> : IEqualityComparer<T>, IEqualityComparer
{
	[Serializable]
	private sealed class DefaultComparer : EqualityComparer<T>
	{
		public override int GetHashCode(T obj)
		{
			return 0;
		}

		public override bool Equals(T x, T y)
		{
			return false;
		}
	}

	private static readonly EqualityComparer<T> _default;

	public static EqualityComparer<T> Default => null;

	static EqualityComparer()
	{
	}

	int IEqualityComparer.GetHashCode(object obj)
	{
		return 0;
	}

	bool IEqualityComparer.Equals(object x, object y)
	{
		return false;
	}

	public abstract int GetHashCode(T obj);

	public abstract bool Equals(T x, T y);
}

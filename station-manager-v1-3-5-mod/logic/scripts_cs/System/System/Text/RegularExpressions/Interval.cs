using System.Runtime.InteropServices;

namespace System.Text.RegularExpressions;

[StructLayout((LayoutKind)0, Size = 12)]
internal struct Interval(int low, int high) : IComparable
{
	public int low = 0;

	public int high = 0;

	public bool contiguous = false;

	public static Interval Empty => default;

	public bool IsDiscontiguous => false;

	public bool IsSingleton => false;

	public bool IsEmpty => false;

	public int Size => 0;

	public bool IsDisjoint(Interval i)
	{
		return false;
	}

	public bool IsAdjacent(Interval i)
	{
		return false;
	}

	public bool Contains(Interval i)
	{
		return false;
	}

	public bool Contains(int i)
	{
		return false;
	}

	public bool Intersects(Interval i)
	{
		return false;
	}

	public void Merge(Interval i)
	{
	}

	public int CompareTo(object o)
	{
		return 0;
	}
}

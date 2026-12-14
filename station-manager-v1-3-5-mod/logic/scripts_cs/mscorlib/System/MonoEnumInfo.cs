using System.Collections;
using System.Collections.Generic;

namespace System;

internal struct MonoEnumInfo
{
	internal class SByteComparer : IComparer<sbyte>, IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}

		public int Compare(sbyte ix, sbyte iy)
		{
			return 0;
		}
	}

	internal class ShortComparer : IComparer<short>, IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}

		public int Compare(short ix, short iy)
		{
			return 0;
		}
	}

	internal class IntComparer : IComparer<int>, IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}

		public int Compare(int ix, int iy)
		{
			return 0;
		}
	}

	internal class LongComparer : IComparer<long>, IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}

		public int Compare(long ix, long iy)
		{
			return 0;
		}
	}

	internal Type utype = null;

	internal Array values = null;

	internal string[] names = null;

	internal Hashtable name_hash = null;

	[ThreadStatic]
	private static Hashtable cache;

	private static Hashtable global_cache;

	private static object global_cache_monitor;

	internal static SByteComparer sbyte_comparer;

	internal static ShortComparer short_comparer;

	internal static IntComparer int_comparer;

	internal static LongComparer long_comparer;

	private static Hashtable Cache => null;

	private MonoEnumInfo(MonoEnumInfo other)
	{
	}

	static MonoEnumInfo()
	{
	}

	private static void get_enum_info(Type enumType, out MonoEnumInfo info)
	{
		info = default;
	}

	internal static void GetInfo(Type enumType, out MonoEnumInfo info)
	{
		info = default;
	}
}

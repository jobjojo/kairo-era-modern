using System.Collections;
using System.Runtime.Serialization;
using Mono.Globalization.Unicode;

namespace System.Globalization;

[Serializable]
public class CompareInfo : IDeserializationCallback
{
	private static readonly bool useManagedCollation;

	private int culture;

	[NonSerialized]
	private string icu_name;

	[NonSerialized]
	private SimpleCollator collator;

	private static Hashtable collators;

	[NonSerialized]
	private static object monitor;

	internal static bool UseManagedCollation => false;

	public int LCID => 0;

	private CompareInfo()
	{
	}

	internal CompareInfo(CultureInfo ci)
	{
	}

	void IDeserializationCallback.OnDeserialization(object sender)
	{
	}

	private void construct_compareinfo(string locale)
	{
	}

	private void free_internal_collator()
	{
	}

	private int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private void assign_sortkey(object key, string source, CompareOptions options)
	{
	}

	private int internal_index(string source, int sindex, int count, string value, CompareOptions options, bool first)
	{
		return 0;
	}

	~CompareInfo()
	{
	}

	private int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	private int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	public virtual int Compare(string string1, string string2)
	{
		return 0;
	}

	public virtual int Compare(string string1, string string2, CompareOptions options)
	{
		return 0;
	}

	public virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options)
	{
		return 0;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public virtual SortKey GetSortKey(string source, CompareOptions options)
	{
		return null;
	}

	public virtual int IndexOf(string source, string value, int startIndex, int count)
	{
		return 0;
	}

	private int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
	{
		return 0;
	}

	private int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
	{
		return 0;
	}

	public virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	public virtual bool IsPrefix(string source, string prefix, CompareOptions options)
	{
		return false;
	}

	public virtual bool IsSuffix(string source, string suffix, CompareOptions options)
	{
		return false;
	}

	public virtual int LastIndexOf(string source, string value, int startIndex, int count)
	{
		return 0;
	}

	public virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options)
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}

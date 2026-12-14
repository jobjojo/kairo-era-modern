using System.Globalization;
using System.Runtime.Serialization;

namespace System.Collections;

[Serializable]
public sealed class Comparer : ISerializable, IComparer
{
	public static readonly Comparer Default;

	public static readonly Comparer DefaultInvariant;

	private CompareInfo m_compareInfo;

	private Comparer()
	{
	}

	public Comparer(CultureInfo culture)
	{
	}

	public int Compare(object a, object b)
	{
		return 0;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

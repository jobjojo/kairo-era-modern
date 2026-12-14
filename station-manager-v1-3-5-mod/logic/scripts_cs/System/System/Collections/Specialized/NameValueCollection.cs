using System.Runtime.Serialization;

namespace System.Collections.Specialized;

[Serializable]
public class NameValueCollection : NameObjectCollectionBase
{
	private string[] cachedAllKeys;

	private string[] cachedAll;

	public NameValueCollection()
	{
	}

	protected NameValueCollection(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void Add(string name, string val)
	{
	}

	public virtual string Get(int index)
	{
		return null;
	}

	private static string AsSingleString(ArrayList values)
	{
		return null;
	}

	public virtual string GetKey(int index)
	{
		return null;
	}

	protected void InvalidateCachedArrays()
	{
	}
}

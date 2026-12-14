using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public class WebHeaderCollection : NameValueCollection, ISerializable
{
	private static readonly Hashtable restricted;

	private static readonly Hashtable multiValue;

	private static readonly Dictionary<string, bool> restricted_response;

	private bool internallyCreated;

	private static bool[] allowed_chars;

	public override int Count => 0;

	public override KeysCollection Keys => null;

	public WebHeaderCollection()
	{
	}

	protected WebHeaderCollection(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	internal WebHeaderCollection(bool internallyCreated)
	{
	}

	static WebHeaderCollection()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override void Add(string name, string value)
	{
	}

	protected void AddWithoutValidate(string headerName, string headerValue)
	{
	}

	public static bool IsRestricted(string headerName)
	{
		return false;
	}

	public override void OnDeserialization(object sender)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public override string Get(int index)
	{
		return null;
	}

	public override string GetKey(int index)
	{
		return null;
	}

	public override IEnumerator GetEnumerator()
	{
		return null;
	}

	internal static bool IsHeaderValue(string value)
	{
		return false;
	}

	internal static bool IsHeaderName(string name)
	{
		return false;
	}
}

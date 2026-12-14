using System.Collections.Specialized;
using System.Net.Security;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	private static HybridDictionary prefixes;

	private static bool isDefaultWebProxySet;

	private static IWebProxy defaultWebProxy;

	private AuthenticationLevel authentication_level;

	private static readonly object lockobj;

	public static IWebProxy DefaultWebProxy => null;

	protected WebRequest()
	{
	}

	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	static WebRequest()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private static void AddDynamicPrefix(string protocol, string implementor)
	{
	}

	private static Exception GetMustImplement()
	{
		return null;
	}

	[System.MonoTODO]
	private static IWebProxy GetDefaultWebProxy()
	{
		return null;
	}

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	internal static void AddPrefix(string prefix, Type type)
	{
	}
}

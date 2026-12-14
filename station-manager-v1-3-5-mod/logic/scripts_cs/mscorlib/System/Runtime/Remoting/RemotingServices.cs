using System.Collections;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Serialization.Formatters.Binary;

namespace System.Runtime.Remoting;

public sealed class RemotingServices
{
	private static Hashtable uri_hash;

	private static BinaryFormatter _serializationFormatter;

	private static BinaryFormatter _deserializationFormatter;

	internal static string app_id;

	private static int next_id;

	private static readonly BindingFlags methodBindings;

	private static readonly MethodInfo FieldSetterMethod;

	private static readonly MethodInfo FieldGetterMethod;

	static RemotingServices()
	{
	}

	internal static MethodBase GetVirtualMethod(Type type, MethodBase method)
	{
		return null;
	}

	public static bool IsTransparentProxy(object proxy)
	{
		return false;
	}

	public static Type GetServerTypeForUri(string URI)
	{
		return null;
	}

	public static object Unmarshal(ObjRef objectRef)
	{
		return null;
	}

	public static object Unmarshal(ObjRef objectRef, bool fRefine)
	{
		return null;
	}

	public static RealProxy GetRealProxy(object proxy)
	{
		return null;
	}

	public static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg)
	{
		return null;
	}

	internal static MethodBase GetMethodBaseFromName(Type type, string methodName, Type[] signature)
	{
		return null;
	}

	private static MethodBase FindInterfaceMethod(Type type, string methodName, Type[] signature)
	{
		return null;
	}

	internal static object CreateClientProxy(ActivatedClientTypeEntry entry, object[] activationAttributes)
	{
		return null;
	}

	internal static object CreateClientProxy(Type objectType, string url, object[] activationAttributes)
	{
		return null;
	}

	internal static object CreateClientProxyForContextBound(Type type, object[] activationAttributes)
	{
		return null;
	}

	internal static Identity GetIdentityForUri(string uri)
	{
		return null;
	}

	private static string RemoveAppNameFromUri(string uri)
	{
		return null;
	}

	internal static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out object clientProxy)
	{
		clientProxy = null;
		return null;
	}

	private static IMessageSink GetClientChannelSinkChain(string url, object channelData, out string objectUri)
	{
		objectUri = null;
		return null;
	}

	internal static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode)
	{
		return null;
	}

	private static void RegisterServerIdentity(ServerIdentity identity)
	{
	}

	internal static object GetProxyForRemoteObject(ObjRef objref, Type classToProxy)
	{
		return null;
	}

	internal static object GetRemoteObject(ObjRef objRef, Type proxyType)
	{
		return null;
	}

	private static void RegisterInternalChannels()
	{
	}

	internal static void DisposeIdentity(Identity ident)
	{
	}

	private static string GetNormalizedUri(string uri)
	{
		return null;
	}
}

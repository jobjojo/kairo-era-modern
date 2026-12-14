using System.Collections;
using System.Reflection;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.Messaging;

[Serializable]
public class MethodCall : ISerializable, IInternalMessage, IMessage, IMethodCallMessage, IMethodMessage, ISerializationRootObject
{
	private string _uri;

	private string _typeName;

	private string _methodName;

	private object[] _args;

	private Type[] _methodSignature;

	private MethodBase _methodBase;

	private LogicalCallContext _callContext;

	private Type[] _genericArguments;

	protected IDictionary ExternalProperties;

	protected IDictionary InternalProperties;

	string IInternalMessage.Uri
	{
		set
		{
		}
	}

	public object[] Args => null;

	public LogicalCallContext LogicalCallContext => null;

	public MethodBase MethodBase => null;

	public string MethodName => null;

	public object MethodSignature => null;

	public virtual IDictionary Properties => null;

	public string TypeName => null;

	public string Uri
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private Type[] GenericArguments => null;

	public MethodCall(Header[] h1)
	{
	}

	internal MethodCall(SerializationInfo info, StreamingContext context)
	{
	}

	internal MethodCall()
	{
	}

	internal virtual void InitMethodProperty(string key, object value)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal virtual void InitDictionary()
	{
	}

	public virtual void Init()
	{
	}

	public void ResolveMethod()
	{
	}

	private Type CastTo(string clientType, Type serverType)
	{
		return null;
	}

	private static string GetTypeNameFromAssemblyQualifiedName(string aqname)
	{
		return null;
	}
}

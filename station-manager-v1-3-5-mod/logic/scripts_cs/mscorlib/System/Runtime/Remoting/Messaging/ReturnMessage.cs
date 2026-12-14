using System.Collections;
using System.Reflection;

namespace System.Runtime.Remoting.Messaging;

public class ReturnMessage : IInternalMessage, IMessage, IMethodMessage, IMethodReturnMessage
{
	private object[] _outArgs;

	private object[] _args;

	private int _outArgsCount;

	private LogicalCallContext _callCtx;

	private object _returnValue;

	private string _uri;

	private Exception _exception;

	private MethodBase _methodBase;

	private string _methodName;

	private Type[] _methodSignature;

	private string _typeName;

	private MethodReturnDictionary _properties;

	private ArgInfo _inArgInfo;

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

	public Exception Exception => null;

	public object[] OutArgs => null;

	public virtual object ReturnValue => null;

	public ReturnMessage(object ret, object[] outArgs, int outArgsCount, LogicalCallContext callCtx, IMethodCallMessage mcm)
	{
	}

	public ReturnMessage(Exception e, IMethodCallMessage mcm)
	{
	}
}

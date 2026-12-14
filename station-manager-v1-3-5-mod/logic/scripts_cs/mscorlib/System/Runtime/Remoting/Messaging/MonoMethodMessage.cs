using System.Reflection;

namespace System.Runtime.Remoting.Messaging;

[Serializable]
internal class MonoMethodMessage : IInternalMessage, IMessage, IMethodCallMessage, IMethodMessage, IMethodReturnMessage
{
	private MonoMethod method;

	private object[] args;

	private byte[] arg_types;

	public LogicalCallContext ctx;

	public object rval;

	public Exception exc;

	private string uri;

	private Type[] methodSignature;

	public object[] Args => null;

	public LogicalCallContext LogicalCallContext => null;

	public MethodBase MethodBase => null;

	public string MethodName => null;

	public object MethodSignature => null;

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

	public int OutArgCount => 0;

	public object[] OutArgs => null;

	public object ReturnValue => null;
}

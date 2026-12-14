using System.Runtime.Remoting.Proxies;

namespace System.Runtime.Remoting.Messaging;

internal class StackBuilderSink : IMessageSink
{
	private MarshalByRefObject _target;

	private RealProxy _rp;

	public StackBuilderSink(MarshalByRefObject obj, bool forceInternalExecute)
	{
	}
}

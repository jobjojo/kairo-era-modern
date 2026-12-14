using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Lifetime;

internal class LeaseSink : IMessageSink
{
	private IMessageSink _nextSink;

	public LeaseSink(IMessageSink nextSink)
	{
	}
}

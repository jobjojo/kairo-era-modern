using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

internal class SynchronizedClientContextSink : IMessageSink
{
	private IMessageSink _next;

	private SynchronizationAttribute _att;

	public SynchronizedClientContextSink(IMessageSink next, SynchronizationAttribute att)
	{
	}
}

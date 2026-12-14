using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts;

internal class SynchronizedServerContextSink : IMessageSink
{
	private IMessageSink _next;

	private SynchronizationAttribute _att;

	public SynchronizedServerContextSink(IMessageSink next, SynchronizationAttribute att)
	{
	}
}

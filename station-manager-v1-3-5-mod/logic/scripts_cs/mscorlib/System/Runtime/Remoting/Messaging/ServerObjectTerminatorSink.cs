namespace System.Runtime.Remoting.Messaging;

internal class ServerObjectTerminatorSink : IMessageSink
{
	private IMessageSink _nextSink;

	public ServerObjectTerminatorSink(IMessageSink nextSink)
	{
	}
}

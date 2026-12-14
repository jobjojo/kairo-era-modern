using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Messaging;

internal class ClientContextTerminatorSink : IMessageSink
{
	private Context _context;

	public ClientContextTerminatorSink(Context ctx)
	{
	}
}

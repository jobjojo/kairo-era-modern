using System.IO;
using Mono.Security.Protocol.Tls.Handshake;

namespace Mono.Security.Protocol.Tls;

internal class ClientRecordProtocol : RecordProtocol
{
	public ClientRecordProtocol(Stream innerStream, ClientContext context)
		: base(null, null)
	{
	}

	public override HandshakeMessage GetMessage(HandshakeType type)
	{
		return null;
	}

	protected override void ProcessHandshakeMessage(TlsStream handMsg)
	{
	}

	private HandshakeMessage createClientHandshakeMessage(HandshakeType type)
	{
		return null;
	}

	private HandshakeMessage createServerHandshakeMessage(HandshakeType type, byte[] buffer)
	{
		return null;
	}
}

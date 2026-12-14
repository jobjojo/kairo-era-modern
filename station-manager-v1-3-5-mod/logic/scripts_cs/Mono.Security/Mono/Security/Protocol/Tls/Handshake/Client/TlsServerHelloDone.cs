namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerHelloDone : HandshakeMessage
{
	public TlsServerHelloDone(Context context, byte[] buffer)
		: base(null, HandshakeType.HelloRequest)
	{
	}

	protected override void ProcessAsSsl3()
	{
	}

	protected override void ProcessAsTls1()
	{
	}
}

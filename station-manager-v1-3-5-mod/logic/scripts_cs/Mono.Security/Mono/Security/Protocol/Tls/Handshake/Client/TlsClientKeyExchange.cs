namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsClientKeyExchange : HandshakeMessage
{
	public TlsClientKeyExchange(Context context)
		: base(null, HandshakeType.HelloRequest)
	{
	}

	protected override void ProcessAsSsl3()
	{
	}

	protected override void ProcessAsTls1()
	{
	}

	public void ProcessCommon(bool sendLength)
	{
	}
}

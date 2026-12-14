namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsClientHello : HandshakeMessage
{
	private byte[] random;

	public TlsClientHello(Context context)
		: base(null, HandshakeType.HelloRequest)
	{
	}

	public override void Update()
	{
	}

	protected override void ProcessAsSsl3()
	{
	}

	protected override void ProcessAsTls1()
	{
	}
}

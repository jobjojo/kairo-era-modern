namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerHello : HandshakeMessage
{
	private SecurityCompressionType compressionMethod;

	private byte[] random;

	private byte[] sessionId;

	private CipherSuite cipherSuite;

	public TlsServerHello(Context context, byte[] buffer)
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

	private void processProtocol(short protocol)
	{
	}
}

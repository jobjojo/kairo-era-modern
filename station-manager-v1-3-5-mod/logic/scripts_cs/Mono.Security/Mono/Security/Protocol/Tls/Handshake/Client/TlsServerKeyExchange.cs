using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerKeyExchange : HandshakeMessage
{
	private RSAParameters rsaParams;

	private byte[] signedParams;

	public TlsServerKeyExchange(Context context, byte[] buffer)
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

	private void verifySignature()
	{
	}
}

using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsClientCertificateVerify : HandshakeMessage
{
	public TlsClientCertificateVerify(Context context)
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

	private RSA getClientCertRSA(RSA privKey)
	{
		return null;
	}

	private byte[] getUnsignedBigInteger(byte[] integer)
	{
		return null;
	}
}

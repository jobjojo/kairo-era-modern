using System.Security.Cryptography.X509Certificates;

namespace Mono.Security.Protocol.Tls;

internal class ClientContext : Context
{
	private SslClientStream sslStream;

	private short clientHelloProtocol;

	public SslClientStream SslStream => null;

	public short ClientHelloProtocol
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public ClientContext(SslClientStream stream, SecurityProtocolType securityProtocolType, string targetHost, X509CertificateCollection clientCertificates)
		: base((SecurityProtocolType)0)
	{
	}

	public override void Clear()
	{
	}
}

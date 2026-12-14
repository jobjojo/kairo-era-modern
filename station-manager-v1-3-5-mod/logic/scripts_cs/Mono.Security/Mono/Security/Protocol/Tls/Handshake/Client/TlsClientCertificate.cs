using System.Security.Cryptography.X509Certificates;

namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsClientCertificate : HandshakeMessage
{
	private bool clientCertSelected;

	private X509Certificate clientCert;

	public X509Certificate ClientCertificate => null;

	public TlsClientCertificate(Context context)
		: base(null, HandshakeType.HelloRequest)
	{
	}

	public override void Update()
	{
	}

	private void GetClientCertificate()
	{
	}

	private void SendCertificates()
	{
	}

	protected override void ProcessAsSsl3()
	{
	}

	protected override void ProcessAsTls1()
	{
	}

	private X509Certificate FindParentCertificate(X509Certificate cert)
	{
		return null;
	}
}

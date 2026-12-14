using Mono.Security.X509;

namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerCertificate : HandshakeMessage
{
	private X509CertificateCollection certificates;

	public TlsServerCertificate(Context context, byte[] buffer)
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

	private bool checkCertificateUsage(X509Certificate cert)
	{
		return false;
	}

	private void validateCertificates(X509CertificateCollection certificates)
	{
	}

	private bool checkServerIdentity(X509Certificate cert)
	{
		return false;
	}

	private bool checkDomainName(string subjectName)
	{
		return false;
	}

	private static bool Match(string hostname, string pattern)
	{
		return false;
	}
}

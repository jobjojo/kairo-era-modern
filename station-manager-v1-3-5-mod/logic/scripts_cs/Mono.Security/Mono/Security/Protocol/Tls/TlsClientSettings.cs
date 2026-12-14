using System.Security.Cryptography.X509Certificates;
using Mono.Security.Cryptography;

namespace Mono.Security.Protocol.Tls;

internal sealed class TlsClientSettings
{
	private string targetHost;

	private X509CertificateCollection certificates;

	private X509Certificate clientCertificate;

	private RSAManaged certificateRSA;

	public string TargetHost
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public X509CertificateCollection Certificates
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public X509Certificate ClientCertificate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void UpdateCertificateRSA()
	{
	}
}

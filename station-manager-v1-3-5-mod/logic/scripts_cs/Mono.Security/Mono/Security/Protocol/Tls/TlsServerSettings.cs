using System.Security.Cryptography;
using Mono.Security.Protocol.Tls.Handshake;
using Mono.Security.X509;

namespace Mono.Security.Protocol.Tls;

internal class TlsServerSettings
{
	private X509CertificateCollection certificates;

	private RSA certificateRSA;

	private RSAParameters rsaParameters;

	private byte[] signedParams;

	private string[] distinguisedNames;

	private bool serverKeyExchange;

	private bool certificateRequest;

	private ClientCertificateType[] certificateTypes;

	public bool ServerKeyExchange
	{
		get
		{
			return false;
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

	public RSA CertificateRSA => null;

	public RSAParameters RsaParameters
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public byte[] SignedParams
	{
		set
		{
		}
	}

	public bool CertificateRequest
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ClientCertificateType[] CertificateTypes
	{
		set
		{
		}
	}

	public string[] DistinguisedNames
	{
		set
		{
		}
	}

	public void UpdateCertificateRSA()
	{
	}
}

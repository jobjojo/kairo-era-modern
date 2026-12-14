using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

public class X509Chain
{
	private StoreLocation location;

	private X509ChainElementCollection elements;

	private X509ChainPolicy policy;

	private X509ChainStatus[] status;

	private static X509ChainStatus[] Empty;

	private int max_path_length;

	private X500DistinguishedName working_issuer_name;

	private AsymmetricAlgorithm working_public_key;

	private X509ChainElement bce_restriction;

	private X509Store roots;

	private X509Store cas;

	private X509Certificate2Collection collection;

	public X509ChainPolicy ChainPolicy => null;

	private X509Store Roots => null;

	private X509Store CertificateAuthorities => null;

	private X509Certificate2Collection CertificateCollection => null;

	public X509Chain()
	{
	}

	public X509Chain(bool useMachineContext)
	{
	}

	[System.MonoTODO]
	public bool Build(X509Certificate2 certificate)
	{
		return false;
	}

	public void Reset()
	{
	}

	private X509ChainStatusFlags BuildChainFrom(X509Certificate2 certificate)
	{
		return X509ChainStatusFlags.NoError;
	}

	private X509Certificate2 SelectBestFromCollection(X509Certificate2 child, X509Certificate2Collection c)
	{
		return null;
	}

	private X509Certificate2 FindParent(X509Certificate2 certificate)
	{
		return null;
	}

	private bool IsChainComplete(X509Certificate2 certificate)
	{
		return false;
	}

	private bool IsSelfIssued(X509Certificate2 certificate)
	{
		return false;
	}

	private void ValidateChain(X509ChainStatusFlags flag)
	{
	}

	private void Process(int n)
	{
	}

	private void PrepareForNextCertificate(int n)
	{
	}

	private void WrapUp()
	{
	}

	private void ProcessCertificateExtensions(X509ChainElement element)
	{
	}

	private bool IsSignedWith(X509Certificate2 signed, AsymmetricAlgorithm pubkey)
	{
		return false;
	}

	private string GetSubjectKeyIdentifier(X509Certificate2 certificate)
	{
		return null;
	}

	private string GetAuthorityKeyIdentifier(X509Certificate2 certificate)
	{
		return null;
	}

	private string GetAuthorityKeyIdentifier(X509Crl crl)
	{
		return null;
	}

	private string GetAuthorityKeyIdentifier(Mono.Security.X509.X509Extension ext)
	{
		return null;
	}

	private void CheckRevocationOnChain(X509ChainStatusFlags flag)
	{
	}

	private X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, int ca, bool online)
	{
		return X509ChainStatusFlags.NoError;
	}

	private X509ChainStatusFlags CheckRevocation(X509Certificate2 certificate, X509Certificate2 ca_cert, bool online)
	{
		return X509ChainStatusFlags.NoError;
	}

	private X509Crl FindCrl(X509Certificate2 caCertificate)
	{
		return null;
	}

	private bool ProcessCrlExtensions(X509Crl crl)
	{
		return false;
	}

	private bool ProcessCrlEntryExtensions(X509Crl.X509CrlEntry entry)
	{
		return false;
	}
}

using System.Text;
using Mono.Security;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

public class X509Certificate2 : X509Certificate
{
	private bool _archived;

	private X509ExtensionCollection _extensions;

	private string _name;

	private string _serial;

	private PublicKey _publicKey;

	private X500DistinguishedName issuer_name;

	private X500DistinguishedName subject_name;

	private Oid signature_algorithm;

	private Mono.Security.X509.X509Certificate _cert;

	private static string empty_error;

	private static byte[] commonName;

	private static byte[] email;

	private static byte[] signedData;

	public X509ExtensionCollection Extensions => null;

	public X500DistinguishedName IssuerName => null;

	public DateTime NotAfter => default;

	public DateTime NotBefore => default;

	public AsymmetricAlgorithm PrivateKey => null;

	public PublicKey PublicKey => null;

	public string SerialNumber => null;

	public Oid SignatureAlgorithm => null;

	public X500DistinguishedName SubjectName => null;

	public string Thumbprint => null;

	public int Version => 0;

	internal Mono.Security.X509.X509Certificate MonoCertificate => null;

	public X509Certificate2(byte[] rawData)
		: base((byte[])null)
	{
	}

	[System.MonoTODO]
	public string GetNameInfo(X509NameType nameType, bool forIssuer)
	{
		return null;
	}

	private ASN1 Find(byte[] oid, ASN1 dn)
	{
		return null;
	}

	private string GetValueAsString(ASN1 pair)
	{
		return null;
	}

	private void ImportPkcs12(byte[] rawData, string password)
	{
	}

	public override void Import(byte[] rawData)
	{
	}

	[System.MonoTODO]
	public override void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override void Import(byte[] rawData, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	public override void Import(string fileName)
	{
	}

	[System.MonoTODO]
	public override void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	[System.MonoTODO]
	public override void Import(string fileName, SecureString password, X509KeyStorageFlags keyStorageFlags)
	{
	}

	private static byte[] Load(string fileName)
	{
		return null;
	}

	public override void Reset()
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override string ToString(bool verbose)
	{
		return null;
	}

	private static void AppendBuffer(StringBuilder sb, byte[] buffer)
	{
	}

	[System.MonoTODO]
	public bool Verify()
	{
		return false;
	}
}

namespace Mono.Security.X509.Extensions;

public class SubjectAltNameExtension : X509Extension
{
	private GeneralNames _names;

	public string[] DNSNames => null;

	public string[] IPAddresses => null;

	public SubjectAltNameExtension(X509Extension extension)
		: base((ASN1)null)
	{
	}

	protected override void Decode()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

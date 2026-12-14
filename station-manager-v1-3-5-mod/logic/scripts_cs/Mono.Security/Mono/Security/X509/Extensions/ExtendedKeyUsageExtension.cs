using System.Collections;

namespace Mono.Security.X509.Extensions;

public class ExtendedKeyUsageExtension : X509Extension
{
	private ArrayList keyPurpose;

	public ArrayList KeyPurpose => null;

	public ExtendedKeyUsageExtension(X509Extension extension)
		: base((ASN1)null)
	{
	}

	protected override void Decode()
	{
	}

	protected override void Encode()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

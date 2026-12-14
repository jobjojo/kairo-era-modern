using System;

namespace Mono.Security.X509.Extensions;

public class NetscapeCertTypeExtension : X509Extension
{
	[Flags]
	public enum CertTypes
	{
		SslClient = 0x80,
		SslServer = 0x40,
		Smime = 0x20,
		ObjectSigning = 0x10,
		SslCA = 4,
		SmimeCA = 2,
		ObjectSigningCA = 1
	}

	private int ctbits;

	public NetscapeCertTypeExtension(X509Extension extension)
		: base((ASN1)null)
	{
	}

	protected override void Decode()
	{
	}

	public bool Support(CertTypes usage)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}

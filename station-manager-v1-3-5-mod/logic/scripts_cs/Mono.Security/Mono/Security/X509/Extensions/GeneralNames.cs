using System.Collections;

namespace Mono.Security.X509.Extensions;

internal class GeneralNames
{
	private ArrayList rfc822Name;

	private ArrayList dnsName;

	private ArrayList directoryNames;

	private ArrayList uris;

	private ArrayList ipAddr;

	public string[] DNSNames => null;

	public string[] IPAddresses => null;

	public GeneralNames(ASN1 sequence)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

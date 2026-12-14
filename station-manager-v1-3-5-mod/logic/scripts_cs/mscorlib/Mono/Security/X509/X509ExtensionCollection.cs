using System.Collections;

namespace Mono.Security.X509;

internal sealed class X509ExtensionCollection : CollectionBase, IEnumerable
{
	private bool readOnly;

	// C# has no syntax for parameterized property 'Item'.
	public X509Extension get_Item(string oid)
	{
		return null;
	}

	public X509ExtensionCollection()
	{
	}

	public X509ExtensionCollection(ASN1 asn1)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public int IndexOf(string oid)
	{
		return 0;
	}
}

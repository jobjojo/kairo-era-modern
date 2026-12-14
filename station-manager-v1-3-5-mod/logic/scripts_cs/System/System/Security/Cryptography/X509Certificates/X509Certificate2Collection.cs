namespace System.Security.Cryptography.X509Certificates;

public class X509Certificate2Collection : X509CertificateCollection
{
	// C# has no syntax for parameterized property 'Item'.
	public X509Certificate2 get_Item(int index)
	{
		return null;
	}

	public X509Certificate2Collection()
	{
	}

	public X509Certificate2Collection(X509Certificate2Collection certificates)
	{
	}

	public int Add(X509Certificate2 certificate)
	{
		return 0;
	}

	[System.MonoTODO]
	public void AddRange(X509Certificate2Collection certificates)
	{
	}

	public bool Contains(X509Certificate2 certificate)
	{
		return false;
	}

	[System.MonoTODO]
	public X509Certificate2Collection Find(X509FindType findType, object findValue, bool validOnly)
	{
		return null;
	}

	public new X509Certificate2Enumerator GetEnumerator()
	{
		return null;
	}
}

using System.Collections;

namespace System.Security.Cryptography.X509Certificates;

public sealed class X509Certificate2Enumerator : IEnumerator
{
	private IEnumerator enumerator;

	object IEnumerator.Current => null;

	public X509Certificate2 Current => null;

	internal X509Certificate2Enumerator(X509Certificate2Collection collection)
	{
	}

	bool IEnumerator.MoveNext()
	{
		return false;
	}

	void IEnumerator.Reset()
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}

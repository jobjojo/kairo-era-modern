using System.Collections;

namespace System.Security.Cryptography;

public sealed class OidEnumerator : IEnumerator
{
	private OidCollection _collection;

	private int _position;

	object IEnumerator.Current => null;

	internal OidEnumerator(OidCollection collection)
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

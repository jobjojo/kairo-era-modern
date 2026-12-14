using System.Collections;
using Mono.Security.X509;

namespace System.Security.Cryptography.X509Certificates;

public sealed class X509ExtensionCollection : ICollection, IEnumerable
{
	private ArrayList _list;

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public X509Extension get_Item(string oid)
	{
		return null;
	}

	internal X509ExtensionCollection(Mono.Security.X509.X509Certificate cert)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public X509ExtensionEnumerator GetEnumerator()
	{
		return null;
	}
}

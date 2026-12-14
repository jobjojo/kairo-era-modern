using System.Collections;

namespace System.Security.Cryptography;

public sealed class OidCollection : ICollection, IEnumerable
{
	private ArrayList _list;

	private bool _readOnly;

	public int Count => 0;

	public bool IsSynchronized => false;

	// C# has no syntax for parameterized property 'Item'.
	public Oid get_Item(int index)
	{
		return null;
	}

	public object SyncRoot => null;

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public int Add(Oid oid)
	{
		return 0;
	}
}

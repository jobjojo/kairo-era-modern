using System;
using System.Collections;

namespace Mono.Security.Protocol.Tls;

internal sealed class CipherSuiteCollection : IEnumerable, ICollection, IList
{
	private ArrayList cipherSuites;

	private SecurityProtocolType protocol;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	// C# has no syntax for parameterized property 'Item'.
	public CipherSuite get_Item(string name)
	{
		return null;
	}

	// C# has no syntax for parameterized property 'Item'.
	public CipherSuite get_Item(int index)
	{
		return null;
	}

	public void set_Item(int index, CipherSuite value)
	{
	}

	// C# has no syntax for parameterized property 'Item'.
	public CipherSuite get_Item(short code)
	{
		return null;
	}

	public int Count => 0;

	public bool IsFixedSize => false;

	public bool IsReadOnly => false;

	public CipherSuiteCollection(SecurityProtocolType protocol)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	void IList.RemoveAt(int index)
	{
	}

	int IList.Add(object value)
	{
		return 0;
	}

	public void CopyTo(Array array, int index)
	{
	}

	public void Clear()
	{
	}

	public int IndexOf(string name)
	{
		return 0;
	}

	public int IndexOf(short code)
	{
		return 0;
	}

	public CipherSuite Add(short code, string name, CipherAlgorithmType cipherType, HashAlgorithmType hashType, ExchangeAlgorithmType exchangeType, bool exportable, bool blockMode, byte keyMaterialSize, byte expandedKeyMaterialSize, short effectiveKeyBytes, byte ivSize, byte blockSize)
	{
		return null;
	}

	private TlsCipherSuite add(TlsCipherSuite cipherSuite)
	{
		return null;
	}

	private SslCipherSuite add(SslCipherSuite cipherSuite)
	{
		return null;
	}

	private bool cultureAwareCompare(string strA, string strB)
	{
		return false;
	}
}

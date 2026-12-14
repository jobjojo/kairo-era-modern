namespace System.Security.Cryptography;

public abstract class KeyedHashAlgorithm : HashAlgorithm
{
	protected byte[] KeyValue;

	public virtual byte[] Key
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	~KeyedHashAlgorithm()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void ZeroizeKey()
	{
	}

	public new static KeyedHashAlgorithm Create()
	{
		return null;
	}

	public new static KeyedHashAlgorithm Create(string algName)
	{
		return null;
	}
}

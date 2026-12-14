using Mono.Security.Cryptography;

namespace System.Security.Cryptography;

public abstract class HMAC : KeyedHashAlgorithm
{
	private bool _disposed;

	private string _hashName;

	private HashAlgorithm _algo;

	private BlockProcessor _block;

	private int _blockSizeValue;

	protected int BlockSizeValue
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string HashName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override byte[] Key
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal BlockProcessor Block => null;

	private byte[] KeySetup(byte[] key, byte padding)
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}

	protected override void HashCore(byte[] rgb, int ib, int cb)
	{
	}

	protected override byte[] HashFinal()
	{
		return null;
	}

	public override void Initialize()
	{
	}

	public new static HMAC Create()
	{
		return null;
	}

	public new static HMAC Create(string algorithmName)
	{
		return null;
	}
}

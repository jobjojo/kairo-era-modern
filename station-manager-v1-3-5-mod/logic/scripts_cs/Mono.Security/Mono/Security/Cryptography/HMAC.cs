using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

internal class HMAC : KeyedHashAlgorithm
{
	private HashAlgorithm hash;

	private bool hashing;

	private byte[] innerPad;

	private byte[] outerPad;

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

	public HMAC(string hashName, byte[] rgbKey)
	{
	}

	public override void Initialize()
	{
	}

	protected override byte[] HashFinal()
	{
		return null;
	}

	protected override void HashCore(byte[] array, int ibStart, int cbSize)
	{
	}

	private void initializePad()
	{
	}
}

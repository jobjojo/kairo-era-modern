using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

internal class MD5SHA1 : HashAlgorithm
{
	private HashAlgorithm md5;

	private HashAlgorithm sha;

	private bool hashing;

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

	public byte[] CreateSignature(RSA rsa)
	{
		return null;
	}

	public bool VerifySignature(RSA rsa, byte[] rgbSignature)
	{
		return false;
	}
}

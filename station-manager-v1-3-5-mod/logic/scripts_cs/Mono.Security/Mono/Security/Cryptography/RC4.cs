using System.Security.Cryptography;

namespace Mono.Security.Cryptography;

public abstract class RC4 : SymmetricAlgorithm
{
	private static KeySizes[] s_legalBlockSizes;

	private static KeySizes[] s_legalKeySizes;

	public override byte[] IV
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RC4()
	{
	}
}

namespace System.Security.Cryptography;

public class SHA1Managed : SHA1
{
	private SHA1Internal sha;

	protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
	{
	}

	protected override byte[] HashFinal()
	{
		return null;
	}

	public override void Initialize()
	{
	}
}

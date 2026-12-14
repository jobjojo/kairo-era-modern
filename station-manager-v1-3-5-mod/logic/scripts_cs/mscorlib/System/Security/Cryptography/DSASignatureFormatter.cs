namespace System.Security.Cryptography;

public class DSASignatureFormatter : AsymmetricSignatureFormatter
{
	private DSA dsa;

	public DSASignatureFormatter()
	{
	}

	public DSASignatureFormatter(AsymmetricAlgorithm key)
	{
	}

	public override byte[] CreateSignature(byte[] rgbHash)
	{
		return null;
	}

	public override void SetHashAlgorithm(string strName)
	{
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

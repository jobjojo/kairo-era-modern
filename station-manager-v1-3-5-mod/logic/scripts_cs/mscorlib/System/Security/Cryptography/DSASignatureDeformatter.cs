namespace System.Security.Cryptography;

public class DSASignatureDeformatter : AsymmetricSignatureDeformatter
{
	private DSA dsa;

	public DSASignatureDeformatter()
	{
	}

	public DSASignatureDeformatter(AsymmetricAlgorithm key)
	{
	}

	public override void SetHashAlgorithm(string strName)
	{
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
	{
		return false;
	}
}

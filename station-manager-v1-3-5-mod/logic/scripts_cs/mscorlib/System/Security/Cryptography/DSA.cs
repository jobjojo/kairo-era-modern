namespace System.Security.Cryptography;

public abstract class DSA : AsymmetricAlgorithm
{
	public new static DSA Create()
	{
		return null;
	}

	public new static DSA Create(string algName)
	{
		return null;
	}

	public abstract byte[] CreateSignature(byte[] rgbHash);

	public abstract DSAParameters ExportParameters(bool includePrivateParameters);

	internal void ZeroizePrivateKey(DSAParameters parameters)
	{
	}

	public override void FromXmlString(string xmlString)
	{
	}

	public abstract void ImportParameters(DSAParameters parameters);

	public override string ToXmlString(bool includePrivateParameters)
	{
		return null;
	}

	public abstract bool VerifySignature(byte[] rgbHash, byte[] rgbSignature);
}

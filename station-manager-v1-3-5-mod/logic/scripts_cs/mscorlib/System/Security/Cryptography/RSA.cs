namespace System.Security.Cryptography;

public abstract class RSA : AsymmetricAlgorithm
{
	public new static RSA Create()
	{
		return null;
	}

	public new static RSA Create(string algName)
	{
		return null;
	}

	public abstract byte[] EncryptValue(byte[] rgb);

	public abstract byte[] DecryptValue(byte[] rgb);

	public abstract RSAParameters ExportParameters(bool includePrivateParameters);

	public abstract void ImportParameters(RSAParameters parameters);

	internal void ZeroizePrivateKey(RSAParameters parameters)
	{
	}

	public override void FromXmlString(string xmlString)
	{
	}

	public override string ToXmlString(bool includePrivateParameters)
	{
		return null;
	}
}

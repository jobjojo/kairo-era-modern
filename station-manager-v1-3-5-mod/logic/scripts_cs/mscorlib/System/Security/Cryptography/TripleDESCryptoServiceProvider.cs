namespace System.Security.Cryptography;

public sealed class TripleDESCryptoServiceProvider : TripleDES
{
	public override void GenerateIV()
	{
	}

	public override void GenerateKey()
	{
	}

	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}
}

namespace System.Security.Cryptography;

public sealed class DESCryptoServiceProvider : DES
{
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}

	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		return null;
	}

	public override void GenerateIV()
	{
	}

	public override void GenerateKey()
	{
	}
}

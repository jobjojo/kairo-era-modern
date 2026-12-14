namespace System.Security.Cryptography;

public sealed class AesManaged : Aes
{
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

	public override int KeySize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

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

	public override ICryptoTransform CreateDecryptor()
	{
		return null;
	}

	public override ICryptoTransform CreateEncryptor()
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}
}

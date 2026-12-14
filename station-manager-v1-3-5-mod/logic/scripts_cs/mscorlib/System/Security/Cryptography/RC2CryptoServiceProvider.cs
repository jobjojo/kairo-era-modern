namespace System.Security.Cryptography;

public sealed class RC2CryptoServiceProvider : RC2
{
	private bool _useSalt;

	public override int EffectiveKeySize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	[MonoTODO]
	public bool UseSalt
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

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

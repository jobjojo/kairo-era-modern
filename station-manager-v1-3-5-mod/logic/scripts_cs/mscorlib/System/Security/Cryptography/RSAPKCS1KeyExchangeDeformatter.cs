namespace System.Security.Cryptography;

public class RSAPKCS1KeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA rsa;

	private RandomNumberGenerator random;

	public override string Parameters
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RandomNumberGenerator RNG
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RSAPKCS1KeyExchangeDeformatter()
	{
	}

	public RSAPKCS1KeyExchangeDeformatter(AsymmetricAlgorithm key)
	{
	}

	public override byte[] DecryptKeyExchange(byte[] rgbIn)
	{
		return null;
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

namespace System.Security.Cryptography;

public class RSAOAEPKeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RSA rsa;

	private RandomNumberGenerator random;

	private byte[] param;

	public byte[] Parameter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override string Parameters => null;

	public RandomNumberGenerator Rng
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RSAOAEPKeyExchangeFormatter()
	{
	}

	public RSAOAEPKeyExchangeFormatter(AsymmetricAlgorithm key)
	{
	}

	public override byte[] CreateKeyExchange(byte[] rgbData)
	{
		return null;
	}

	public override byte[] CreateKeyExchange(byte[] rgbData, Type symAlgType)
	{
		return null;
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

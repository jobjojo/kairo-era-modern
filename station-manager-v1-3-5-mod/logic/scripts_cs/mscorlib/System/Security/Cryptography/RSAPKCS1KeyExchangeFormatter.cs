namespace System.Security.Cryptography;

public class RSAPKCS1KeyExchangeFormatter : AsymmetricKeyExchangeFormatter
{
	private RSA rsa;

	private RandomNumberGenerator random;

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

	public override string Parameters => null;

	public RSAPKCS1KeyExchangeFormatter()
	{
	}

	public RSAPKCS1KeyExchangeFormatter(AsymmetricAlgorithm key)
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

	private void SetRSAKey(AsymmetricAlgorithm key)
	{
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

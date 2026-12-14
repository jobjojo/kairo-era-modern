namespace System.Security.Cryptography;

public class RSAOAEPKeyExchangeDeformatter : AsymmetricKeyExchangeDeformatter
{
	private RSA rsa;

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

	public RSAOAEPKeyExchangeDeformatter()
	{
	}

	public RSAOAEPKeyExchangeDeformatter(AsymmetricAlgorithm key)
	{
	}

	public override byte[] DecryptKeyExchange(byte[] rgbData)
	{
		return null;
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

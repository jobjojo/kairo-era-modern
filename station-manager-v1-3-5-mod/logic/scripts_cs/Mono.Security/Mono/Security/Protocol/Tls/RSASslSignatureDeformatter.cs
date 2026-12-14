using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls;

internal class RSASslSignatureDeformatter : AsymmetricSignatureDeformatter
{
	private RSA key;

	private HashAlgorithm hash;

	public RSASslSignatureDeformatter(AsymmetricAlgorithm key)
	{
	}

	public override bool VerifySignature(byte[] rgbHash, byte[] rgbSignature)
	{
		return false;
	}

	public override void SetHashAlgorithm(string strName)
	{
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

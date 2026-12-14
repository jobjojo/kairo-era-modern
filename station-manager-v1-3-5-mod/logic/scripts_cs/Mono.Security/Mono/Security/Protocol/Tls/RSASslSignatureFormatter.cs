using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls;

internal class RSASslSignatureFormatter : AsymmetricSignatureFormatter
{
	private RSA key;

	private HashAlgorithm hash;

	public RSASslSignatureFormatter(AsymmetricAlgorithm key)
	{
	}

	public override byte[] CreateSignature(byte[] rgbHash)
	{
		return null;
	}

	public override void SetHashAlgorithm(string strName)
	{
	}

	public override void SetKey(AsymmetricAlgorithm key)
	{
	}
}

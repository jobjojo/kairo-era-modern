namespace System.Security.Cryptography;

internal class RSAPKCS1SHA1SignatureDescription : SignatureDescription
{
	public override AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
	{
		return null;
	}
}

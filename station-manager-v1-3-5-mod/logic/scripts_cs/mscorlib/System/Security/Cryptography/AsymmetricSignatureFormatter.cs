namespace System.Security.Cryptography;

public abstract class AsymmetricSignatureFormatter
{
	public abstract void SetHashAlgorithm(string strName);

	public abstract void SetKey(AsymmetricAlgorithm key);

	public abstract byte[] CreateSignature(byte[] rgbHash);

	public virtual byte[] CreateSignature(HashAlgorithm hash)
	{
		return null;
	}
}

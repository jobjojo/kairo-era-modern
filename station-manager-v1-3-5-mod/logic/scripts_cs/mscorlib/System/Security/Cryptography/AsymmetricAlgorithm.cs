namespace System.Security.Cryptography;

public abstract class AsymmetricAlgorithm : IDisposable
{
	protected int KeySizeValue;

	protected KeySizes[] LegalKeySizesValue;

	public abstract string KeyExchangeAlgorithm { get; }

	public virtual int KeySize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual KeySizes[] LegalKeySizes => null;

	public abstract string SignatureAlgorithm { get; }

	void IDisposable.Dispose()
	{
	}

	public void Clear()
	{
	}

	protected abstract void Dispose(bool disposing);

	public abstract void FromXmlString(string xmlString);

	public abstract string ToXmlString(bool includePrivateParameters);

	public static AsymmetricAlgorithm Create()
	{
		return null;
	}

	public static AsymmetricAlgorithm Create(string algName)
	{
		return null;
	}

	internal static byte[] GetNamedParam(string xml, string param)
	{
		return null;
	}
}

namespace System.Security.Cryptography;

public abstract class TripleDES : SymmetricAlgorithm
{
	public override byte[] Key
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static bool IsWeakKey(byte[] rgbKey)
	{
		return false;
	}

	public new static TripleDES Create()
	{
		return null;
	}

	public new static TripleDES Create(string str)
	{
		return null;
	}
}

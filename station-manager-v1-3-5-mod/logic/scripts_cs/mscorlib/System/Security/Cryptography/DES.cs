namespace System.Security.Cryptography;

public abstract class DES : SymmetricAlgorithm
{
	private const int keySizeByte = 8;

	internal static readonly byte[,] weakKeys;

	internal static readonly byte[,] semiWeakKeys;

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

	public new static DES Create()
	{
		return null;
	}

	public new static DES Create(string algName)
	{
		return null;
	}

	public static bool IsWeakKey(byte[] rgbKey)
	{
		return false;
	}

	public static bool IsSemiWeakKey(byte[] rgbKey)
	{
		return false;
	}
}

namespace System.Security.Cryptography;

public abstract class RandomNumberGenerator
{
	public static RandomNumberGenerator Create()
	{
		return null;
	}

	public static RandomNumberGenerator Create(string rngName)
	{
		return null;
	}

	public abstract void GetBytes(byte[] data);

	public abstract void GetNonZeroBytes(byte[] data);
}

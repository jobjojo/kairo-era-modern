namespace System.Security.Cryptography;

public class HMACSHA512 : HMAC
{
	private static bool legacy_mode;

	private bool legacy;

	public bool ProduceLegacyHmacValues
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public HMACSHA512()
	{
	}

	public HMACSHA512(byte[] key)
	{
	}

	static HMACSHA512()
	{
	}
}

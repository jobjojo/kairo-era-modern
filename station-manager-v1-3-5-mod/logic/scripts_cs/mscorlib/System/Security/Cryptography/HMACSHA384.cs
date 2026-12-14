namespace System.Security.Cryptography;

public class HMACSHA384 : HMAC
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

	public HMACSHA384()
	{
	}

	public HMACSHA384(byte[] key)
	{
	}

	static HMACSHA384()
	{
	}
}

namespace System.Security.Cryptography;

public class PasswordDeriveBytes : DeriveBytes
{
	private string HashNameValue;

	private byte[] SaltValue;

	private int IterationsValue;

	private HashAlgorithm hash;

	private int state;

	private byte[] password;

	private byte[] initial;

	private byte[] output;

	private int position;

	private int hashnumber;

	public string HashName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int IterationCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte[] Salt
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt)
	{
	}

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, CspParameters cspParams)
	{
	}

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, string strHashName, int iterations)
	{
	}

	public PasswordDeriveBytes(string strPassword, byte[] rgbSalt, string strHashName, int iterations, CspParameters cspParams)
	{
	}

	public PasswordDeriveBytes(byte[] password, byte[] salt)
	{
	}

	public PasswordDeriveBytes(byte[] password, byte[] salt, CspParameters cspParams)
	{
	}

	public PasswordDeriveBytes(byte[] password, byte[] salt, string hashName, int iterations)
	{
	}

	public PasswordDeriveBytes(byte[] password, byte[] salt, string hashName, int iterations, CspParameters cspParams)
	{
	}

	~PasswordDeriveBytes()
	{
	}

	private void Prepare(string strPassword, byte[] rgbSalt, string strHashName, int iterations)
	{
	}

	private void Prepare(byte[] password, byte[] rgbSalt, string strHashName, int iterations)
	{
	}

	public byte[] CryptDeriveKey(string algname, string alghashname, int keySize, byte[] rgbIV)
	{
		return null;
	}

	[Obsolete]
	public override byte[] GetBytes(int cb)
	{
		return null;
	}

	public override void Reset()
	{
	}
}

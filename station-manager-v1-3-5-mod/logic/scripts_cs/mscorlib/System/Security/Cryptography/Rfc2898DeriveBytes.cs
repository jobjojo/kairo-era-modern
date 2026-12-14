namespace System.Security.Cryptography;

public class Rfc2898DeriveBytes : DeriveBytes
{
	private const int defaultIterations = 1000;

	private int _iteration;

	private byte[] _salt;

	private HMACSHA1 _hmac;

	private byte[] _buffer;

	private int _pos;

	private int _f;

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

	public Rfc2898DeriveBytes(string password, byte[] salt)
	{
	}

	public Rfc2898DeriveBytes(string password, byte[] salt, int iterations)
	{
	}

	public Rfc2898DeriveBytes(byte[] password, byte[] salt, int iterations)
	{
	}

	public Rfc2898DeriveBytes(string password, int saltSize)
	{
	}

	public Rfc2898DeriveBytes(string password, int saltSize, int iterations)
	{
	}

	private byte[] F(byte[] s, int c, int i)
	{
		return null;
	}

	public override byte[] GetBytes(int cb)
	{
		return null;
	}

	public override void Reset()
	{
	}
}

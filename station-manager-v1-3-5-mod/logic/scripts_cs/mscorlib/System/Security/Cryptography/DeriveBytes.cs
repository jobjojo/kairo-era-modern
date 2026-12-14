namespace System.Security.Cryptography;

public abstract class DeriveBytes
{
	public abstract byte[] GetBytes(int cb);

	public abstract void Reset();
}

using System.IO;

namespace System.Security.Cryptography;

public abstract class HashAlgorithm : IDisposable, ICryptoTransform
{
	protected internal byte[] HashValue;

	protected int HashSizeValue;

	protected int State;

	private bool disposed;

	public virtual bool CanTransformMultipleBlocks => false;

	public virtual bool CanReuseTransform => false;

	public virtual byte[] Hash => null;

	public virtual int HashSize => 0;

	public virtual int InputBlockSize => 0;

	public virtual int OutputBlockSize => 0;

	void IDisposable.Dispose()
	{
	}

	public void Clear()
	{
	}

	public byte[] ComputeHash(byte[] buffer)
	{
		return null;
	}

	public byte[] ComputeHash(byte[] buffer, int offset, int count)
	{
		return null;
	}

	public byte[] ComputeHash(Stream inputStream)
	{
		return null;
	}

	public static HashAlgorithm Create()
	{
		return null;
	}

	public static HashAlgorithm Create(string hashName)
	{
		return null;
	}

	protected abstract void HashCore(byte[] array, int ibStart, int cbSize);

	protected abstract byte[] HashFinal();

	public abstract void Initialize();

	protected virtual void Dispose(bool disposing)
	{
	}

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		return 0;
	}

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		return null;
	}
}

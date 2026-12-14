namespace System.Security.Cryptography;

public class ToBase64Transform : IDisposable, ICryptoTransform
{
	private const int inputBlockSize = 3;

	private const int outputBlockSize = 4;

	private bool m_disposed;

	public bool CanTransformMultipleBlocks => false;

	public virtual bool CanReuseTransform => false;

	public int InputBlockSize => 0;

	public int OutputBlockSize => 0;

	void IDisposable.Dispose()
	{
	}

	~ToBase64Transform()
	{
	}

	public void Clear()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		return 0;
	}

	internal static void InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
	}

	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		return null;
	}

	internal static byte[] InternalTransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		return null;
	}
}

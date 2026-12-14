namespace System.Security.Cryptography;

public sealed class RijndaelManagedTransform : IDisposable, ICryptoTransform
{
	private RijndaelTransform _st;

	private int _bs;

	public int BlockSizeValue => 0;

	public bool CanTransformMultipleBlocks => false;

	public bool CanReuseTransform => false;

	public int InputBlockSize => 0;

	public int OutputBlockSize => 0;

	internal RijndaelManagedTransform(Rijndael algo, bool encryption, byte[] key, byte[] iv)
	{
	}

	void IDisposable.Dispose()
	{
	}

	public void Clear()
	{
	}

	[MonoTODO]
	public void Reset()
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

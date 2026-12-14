namespace System.Security.Cryptography;

public class FromBase64Transform : IDisposable, ICryptoTransform
{
	private const byte TerminatorByte = 61;

	private FromBase64TransformMode mode;

	private byte[] accumulator;

	private int accPtr;

	private bool m_disposed;

	private byte[] lookupTable;

	public bool CanTransformMultipleBlocks => false;

	public virtual bool CanReuseTransform => false;

	public int InputBlockSize => 0;

	public int OutputBlockSize => 0;

	public FromBase64Transform()
	{
	}

	public FromBase64Transform(FromBase64TransformMode whitespaces)
	{
	}

	void IDisposable.Dispose()
	{
	}

	~FromBase64Transform()
	{
	}

	public void Clear()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	private byte lookup(byte input)
	{
		return 0;
	}

	private int ProcessBlock(byte[] output, int offset)
	{
		return 0;
	}

	private void CheckInputParameters(byte[] inputBuffer, int inputOffset, int inputCount)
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

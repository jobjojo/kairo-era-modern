using System.Text;

namespace System.IO;

[Serializable]
public class BinaryWriter : IDisposable
{
	public static readonly BinaryWriter Null;

	protected Stream OutStream;

	private Encoding m_encoding;

	private byte[] buffer;

	private bool disposed;

	protected BinaryWriter()
	{
	}

	public BinaryWriter(Stream output)
	{
	}

	public BinaryWriter(Stream output, Encoding encoding)
	{
	}

	void IDisposable.Dispose()
	{
	}

	public virtual void Close()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual void Write(bool value)
	{
	}

	public virtual void Write(byte value)
	{
	}

	public virtual void Write(byte[] buffer, int index, int count)
	{
	}

	public virtual void Write(short value)
	{
	}

	public virtual void Write(int value)
	{
	}

	public virtual void Write(long value)
	{
	}
}

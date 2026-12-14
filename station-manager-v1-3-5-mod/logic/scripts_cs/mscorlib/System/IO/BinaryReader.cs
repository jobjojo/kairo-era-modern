using System.Text;

namespace System.IO;

public class BinaryReader : IDisposable
{
	private Stream m_stream;

	private Encoding m_encoding;

	private byte[] m_buffer;

	private Decoder decoder;

	private char[] charBuffer;

	private bool m_disposed;

	public virtual Stream BaseStream => null;

	public BinaryReader(Stream input)
	{
	}

	public BinaryReader(Stream input, Encoding encoding)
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

	protected virtual void FillBuffer(int numBytes)
	{
	}

	public virtual int Read()
	{
		return 0;
	}

	public virtual int Read(byte[] buffer, int index, int count)
	{
		return 0;
	}

	public virtual int Read(char[] buffer, int index, int count)
	{
		return 0;
	}

	private int ReadCharBytes(char[] buffer, int index, int count, out int bytes_read)
	{
		bytes_read = default;
		return 0;
	}

	protected int Read7BitEncodedInt()
	{
		return 0;
	}

	public virtual bool ReadBoolean()
	{
		return false;
	}

	public virtual byte ReadByte()
	{
		return 0;
	}

	public virtual byte[] ReadBytes(int count)
	{
		return null;
	}

	public virtual char ReadChar()
	{
		return '\0';
	}

	public virtual decimal ReadDecimal()
	{
		return 0m;
	}

	public virtual double ReadDouble()
	{
		return 0.0;
	}

	public virtual short ReadInt16()
	{
		return 0;
	}

	public virtual int ReadInt32()
	{
		return 0;
	}

	public virtual long ReadInt64()
	{
		return 0L;
	}

	public virtual sbyte ReadSByte()
	{
		return 0;
	}

	public virtual string ReadString()
	{
		return null;
	}

	public virtual float ReadSingle()
	{
		return 0f;
	}

	public virtual ushort ReadUInt16()
	{
		return 0;
	}

	public virtual uint ReadUInt32()
	{
		return 0u;
	}

	public virtual ulong ReadUInt64()
	{
		return 0uL;
	}

	private void CheckBuffer(int length)
	{
	}
}

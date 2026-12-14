using System.IO;

namespace Mono.Security.Protocol.Tls;

internal class TlsStream : Stream
{
	private bool canRead;

	private bool canWrite;

	private MemoryStream buffer;

	private byte[] temp;

	public bool EOF => false;

	public override bool CanWrite => false;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public override long Length => 0L;

	public TlsStream()
	{
	}

	public TlsStream(byte[] data)
	{
	}

	private byte[] ReadSmallValue(int length)
	{
		return null;
	}

	public new byte ReadByte()
	{
		return 0;
	}

	public short ReadInt16()
	{
		return 0;
	}

	public int ReadInt24()
	{
		return 0;
	}

	public byte[] ReadBytes(int count)
	{
		return null;
	}

	public void Write(byte value)
	{
	}

	public void Write(short value)
	{
	}

	public void WriteInt24(int value)
	{
	}

	public void Write(int value)
	{
	}

	public void Write(byte[] buffer)
	{
	}

	public void Reset()
	{
	}

	public byte[] ToArray()
	{
		return null;
	}

	public override void Flush()
	{
	}

	public override void SetLength(long length)
	{
	}

	public override long Seek(long offset, SeekOrigin loc)
	{
		return 0L;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}
}

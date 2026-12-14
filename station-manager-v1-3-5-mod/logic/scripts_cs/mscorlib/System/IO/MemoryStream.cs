using System.Runtime.InteropServices;

namespace System.IO;

[Serializable]
[MonoTODO]
public class MemoryStream : Stream
{
	private bool canWrite;

	private bool allowGetBuffer;

	private int capacity;

	private int length;

	private byte[] internalBuffer;

	private int initialIndex;

	private bool expandable;

	private bool streamClosed;

	private int position;

	private int dirty_bytes;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public virtual int Capacity
	{
		set
		{
		}
	}

	public override long Length => 0L;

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

	public MemoryStream()
	{
	}

	public MemoryStream(int capacity)
	{
	}

	public MemoryStream(byte[] buffer)
	{
	}

	public MemoryStream(byte[] buffer, int index, int count)
	{
	}

	private void InternalConstructor(byte[] buffer, int index, int count, bool writable, bool publicallyVisible)
	{
	}

	private void CheckIfClosedThrowDisposed()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	public virtual byte[] GetBuffer()
	{
		return null;
	}

	public override int Read([In][Out] byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override int ReadByte()
	{
		return 0;
	}

	public override long Seek(long offset, SeekOrigin loc)
	{
		return 0L;
	}

	private int CalculateNewCapacity(int minimum)
	{
		return 0;
	}

	private void Expand(int newSize)
	{
	}

	public override void SetLength(long value)
	{
	}

	public virtual byte[] ToArray()
	{
		return null;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override void WriteByte(byte value)
	{
	}
}

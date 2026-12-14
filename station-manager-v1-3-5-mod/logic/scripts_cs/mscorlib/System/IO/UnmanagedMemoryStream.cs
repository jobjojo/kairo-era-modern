using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.IO;

public class UnmanagedMemoryStream : Stream
{
	private long length;

	private bool closed;

	private long capacity;

	private FileAccess fileaccess;

	private IntPtr initial_pointer;

	private long initial_position;

	private long current_position;

	private EventHandler m_Closed;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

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

	internal event EventHandler Closed
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
		}
	}

	public unsafe UnmanagedMemoryStream(byte* pointer, long length)
	{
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

	public override void SetLength(long value)
	{
	}

	public override void Flush()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	public override void WriteByte(byte value)
	{
	}

	protected unsafe void Initialize(byte* pointer, long length, long capacity, FileAccess access)
	{
	}
}

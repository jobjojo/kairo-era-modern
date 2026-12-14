using System.Runtime.InteropServices;

namespace System.IO;

public class FileStream : Stream
{
	private delegate int ReadDelegate(byte[] buffer, int offset, int count);

	private delegate void WriteDelegate(byte[] buffer, int offset, int count);

	private FileAccess access;

	private bool owner;

	private bool async;

	private bool canseek;

	private long append_startpos;

	private bool anonymous;

	private byte[] buf;

	private int buf_size;

	private int buf_length;

	private int buf_offset;

	private bool buf_dirty;

	private long buf_start;

	private string name;

	private IntPtr handle;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override bool CanSeek => false;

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

	[Obsolete]
	public FileStream(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync)
	{
	}

	internal FileStream(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool noBuffering)
	{
	}

	public FileStream(string path, FileMode mode, FileAccess access)
	{
	}

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share)
	{
	}

	public FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize)
	{
	}

	internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool isAsync, bool anonymous)
	{
	}

	internal FileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options)
	{
	}

	public override int ReadByte()
	{
		return 0;
	}

	public override void WriteByte(byte value)
	{
	}

	public override int Read([In][Out] byte[] array, int offset, int count)
	{
		return 0;
	}

	private int ReadInternal(byte[] dest, int offset, int count)
	{
		return 0;
	}

	public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override void Write(byte[] array, int offset, int count)
	{
	}

	private void WriteInternal(byte[] src, int offset, int count)
	{
	}

	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
	{
		return null;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public override void Flush()
	{
	}

	~FileStream()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private int ReadSegment(byte[] dest, int dest_offset, int count)
	{
		return 0;
	}

	private int WriteSegment(byte[] src, int src_offset, int count)
	{
		return 0;
	}

	private void FlushBuffer(Stream st)
	{
	}

	private void FlushBuffer()
	{
	}

	private void FlushBufferIfDirty()
	{
	}

	private void RefillBuffer()
	{
	}

	private int ReadData(IntPtr handle, byte[] buf, int offset, int count)
	{
		return 0;
	}

	private void InitBuffer(int size, bool noBuffering)
	{
	}

	private string GetSecureFileName(string filename)
	{
		return null;
	}

	private string GetSecureFileName(string filename, bool full)
	{
		return null;
	}
}

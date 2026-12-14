using System.Text;

namespace System.IO;

[Serializable]
public class StreamWriter : TextWriter
{
	private Encoding internalEncoding;

	private Stream internalStream;

	private bool iflush;

	private byte[] byte_buf;

	private int byte_pos;

	private char[] decode_buf;

	private int decode_pos;

	private bool DisposedAlready;

	private bool preamble_done;

	public new static readonly StreamWriter Null;

	public virtual bool AutoFlush
	{
		set
		{
		}
	}

	public override Encoding Encoding => null;

	public StreamWriter(Stream stream, Encoding encoding)
	{
	}

	public StreamWriter(Stream stream, Encoding encoding, int bufferSize)
	{
	}

	public StreamWriter(string path, bool append, Encoding encoding)
	{
	}

	public StreamWriter(string path, bool append, Encoding encoding, int bufferSize)
	{
	}

	internal void Initialize(Encoding encoding, int bufferSize)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Flush()
	{
	}

	private void FlushBytes()
	{
	}

	private void Decode()
	{
	}

	public override void Write(char[] buffer, int index, int count)
	{
	}

	private void LowLevelWrite(char[] buffer, int index, int count)
	{
	}

	private void LowLevelWrite(string s)
	{
	}

	public override void Write(char value)
	{
	}

	public override void Write(char[] buffer)
	{
	}

	public override void Write(string value)
	{
	}

	public override void Close()
	{
	}

	~StreamWriter()
	{
	}
}

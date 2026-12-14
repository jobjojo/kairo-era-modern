using System.Runtime.InteropServices;
using System.Text;

namespace System.IO;

[Serializable]
public class StreamReader : TextReader
{
	private class NullStreamReader : StreamReader
	{
		public override Stream BaseStream => null;

		public override int Peek()
		{
			return 0;
		}

		public override int Read()
		{
			return 0;
		}

		public override int Read([In][Out] char[] buffer, int index, int count)
		{
			return 0;
		}

		public override string ReadLine()
		{
			return null;
		}

		public override string ReadToEnd()
		{
			return null;
		}
	}

	private byte[] input_buffer;

	private char[] decoded_buffer;

	private int decoded_count;

	private int pos;

	private int buffer_size;

	private int do_checks;

	private Encoding encoding;

	private Decoder decoder;

	private Stream base_stream;

	private bool mayBlock;

	private StringBuilder line_builder;

	public new static readonly StreamReader Null;

	private bool foundCR;

	public virtual Stream BaseStream => null;

	internal StreamReader()
	{
	}

	public StreamReader(Stream stream, Encoding encoding)
	{
	}

	public StreamReader(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
	{
	}

	public StreamReader(string path)
	{
	}

	public StreamReader(string path, Encoding encoding)
	{
	}

	public StreamReader(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
	{
	}

	internal void Initialize(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize)
	{
	}

	public override void Close()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private int DoChecks(int count)
	{
		return 0;
	}

	private int ReadBuffer()
	{
		return 0;
	}

	public override int Peek()
	{
		return 0;
	}

	public override int Read()
	{
		return 0;
	}

	public override int Read([In][Out] char[] buffer, int index, int count)
	{
		return 0;
	}

	private int FindNextEOL()
	{
		return 0;
	}

	public override string ReadLine()
	{
		return null;
	}

	public override string ReadToEnd()
	{
		return null;
	}
}

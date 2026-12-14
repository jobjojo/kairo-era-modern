using System.Text;

namespace System.IO;

[Serializable]
internal class SynchronizedWriter : TextWriter
{
	private TextWriter writer;

	private bool neverClose;

	public override Encoding Encoding => null;

	public SynchronizedWriter(TextWriter writer, bool neverClose)
	{
	}

	public override void Close()
	{
	}

	public override void Flush()
	{
	}

	public override void Write(char value)
	{
	}

	public override void Write(char[] value)
	{
	}

	public override void Write(string value)
	{
	}

	public override void Write(char[] buffer, int index, int count)
	{
	}

	public override void WriteLine()
	{
	}

	public override void WriteLine(string value)
	{
	}
}

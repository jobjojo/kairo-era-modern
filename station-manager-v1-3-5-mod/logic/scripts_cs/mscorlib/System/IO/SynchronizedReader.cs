namespace System.IO;

[Serializable]
internal class SynchronizedReader : TextReader
{
	private TextReader reader;

	public SynchronizedReader(TextReader reader)
	{
	}

	public override void Close()
	{
	}

	public override int Peek()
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

	public override int Read()
	{
		return 0;
	}

	public override int Read(char[] buffer, int index, int count)
	{
		return 0;
	}
}

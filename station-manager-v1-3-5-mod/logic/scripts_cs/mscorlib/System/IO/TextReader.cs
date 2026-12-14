using System.Runtime.InteropServices;

namespace System.IO;

[Serializable]
public abstract class TextReader : IDisposable
{
	private class NullTextReader : TextReader
	{
		public override string ReadLine()
		{
			return null;
		}
	}

	public static readonly TextReader Null;

	static TextReader()
	{
	}

	public virtual void Close()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual int Peek()
	{
		return 0;
	}

	public virtual int Read()
	{
		return 0;
	}

	public virtual int Read([In][Out] char[] buffer, int index, int count)
	{
		return 0;
	}

	public virtual string ReadLine()
	{
		return null;
	}

	public virtual string ReadToEnd()
	{
		return null;
	}

	public static TextReader Synchronized(TextReader reader)
	{
		return null;
	}
}

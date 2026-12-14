using System.Text;

namespace System.IO;

[Serializable]
public abstract class TextWriter : IDisposable
{
	private sealed class NullTextWriter : TextWriter
	{
		public override Encoding Encoding => null;

		public override void Write(string s)
		{
		}

		public override void Write(char value)
		{
		}

		public override void Write(char[] value, int index, int count)
		{
		}
	}

	protected char[] CoreNewLine;

	public static readonly TextWriter Null;

	public abstract Encoding Encoding { get; }

	public virtual void Close()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}

	public virtual void Flush()
	{
	}

	internal static TextWriter Synchronized(TextWriter writer, bool neverClose)
	{
		return null;
	}

	public virtual void Write(char value)
	{
	}

	public virtual void Write(char[] buffer)
	{
	}

	public virtual void Write(string value)
	{
	}

	public virtual void Write(char[] buffer, int index, int count)
	{
	}

	public virtual void WriteLine()
	{
	}

	public virtual void WriteLine(string value)
	{
	}
}

namespace System.Text.RegularExpressions.Syntax;

internal class AnchorInfo
{
	private Expression expr;

	private Position pos;

	private int offset;

	private string str;

	private int width;

	private bool ignore;

	public int Offset => 0;

	public int Width => 0;

	public int Length => 0;

	public bool IsUnknownWidth => false;

	public bool IsComplete => false;

	public string Substring => null;

	public bool IgnoreCase => false;

	public Position Position => Position.Any;

	public bool IsSubstring => false;

	public bool IsPosition => false;

	public AnchorInfo(Expression expr, int width)
	{
	}

	public AnchorInfo(Expression expr, int offset, int width, string str, bool ignore)
	{
	}

	public AnchorInfo(Expression expr, int offset, int width, Position pos)
	{
	}

	public Interval GetInterval(int start)
	{
		return default;
	}
}

namespace System.Text.RegularExpressions.Syntax;

internal class Literal : Expression
{
	private string str;

	private bool ignore;

	public Literal(string str, bool ignore)
	{
	}

	public static void CompileLiteral(string str, ICompiler cmp, bool ignore, bool reverse)
	{
	}

	public override void Compile(ICompiler cmp, bool reverse)
	{
	}

	public override void GetWidth(out int min, out int max)
	{
		min = default;
		max = default;
	}

	public override AnchorInfo GetAnchorInfo(bool reverse)
	{
		return null;
	}

	public override bool IsComplex()
	{
		return false;
	}
}

namespace System.Text.RegularExpressions.Syntax;

internal class PositionAssertion : Expression
{
	private Position pos;

	public PositionAssertion(Position pos)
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

	public override bool IsComplex()
	{
		return false;
	}

	public override AnchorInfo GetAnchorInfo(bool revers)
	{
		return null;
	}
}

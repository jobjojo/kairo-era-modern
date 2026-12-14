namespace System.Text.RegularExpressions.Syntax;

internal class Group : CompositeExpression
{
	public void AppendExpression(Expression e)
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
}

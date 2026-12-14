namespace System.Text.RegularExpressions.Syntax;

internal class Alternation : CompositeExpression
{
	public ExpressionCollection Alternatives => null;

	public void AddAlternative(Expression e)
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
}

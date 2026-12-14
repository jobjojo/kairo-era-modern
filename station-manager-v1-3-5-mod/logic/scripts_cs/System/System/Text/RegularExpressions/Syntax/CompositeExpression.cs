namespace System.Text.RegularExpressions.Syntax;

internal abstract class CompositeExpression : Expression
{
	private ExpressionCollection expressions;

	protected ExpressionCollection Expressions => null;

	public CompositeExpression()
	{
	}

	protected void GetWidth(out int min, out int max, int count)
	{
		min = default;
		max = default;
	}

	public override bool IsComplex()
	{
		return false;
	}
}

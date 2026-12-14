namespace System.Linq.Expressions;

public sealed class ConditionalExpression : Expression
{
	private Expression test;

	private Expression if_true;

	private Expression if_false;

	public Expression Test => null;

	public Expression IfTrue => null;

	public Expression IfFalse => null;
}

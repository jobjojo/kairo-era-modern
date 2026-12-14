namespace System.Linq.Expressions;

public sealed class BinaryExpression : Expression
{
	private Expression left;

	private Expression right;

	private LambdaExpression conversion;

	public Expression Left => null;

	public Expression Right => null;

	public LambdaExpression Conversion => null;
}

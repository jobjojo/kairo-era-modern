namespace System.Linq.Expressions;

public sealed class Expression<TDelegate> : LambdaExpression
{
}
public abstract class Expression
{
	private ExpressionType node_type;

	private Type type;

	public ExpressionType NodeType => ExpressionType.Add;

	public Type Type => null;

	public override string ToString()
	{
		return null;
	}
}

using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public class LambdaExpression : Expression
{
	private Expression body;

	private ReadOnlyCollection<ParameterExpression> parameters;

	public Expression Body => null;

	public ReadOnlyCollection<ParameterExpression> Parameters => null;
}

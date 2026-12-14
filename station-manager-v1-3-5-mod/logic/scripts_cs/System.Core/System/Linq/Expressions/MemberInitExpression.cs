using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

public sealed class MemberInitExpression : Expression
{
	private NewExpression new_expression;

	private ReadOnlyCollection<MemberBinding> bindings;

	public NewExpression NewExpression => null;

	public ReadOnlyCollection<MemberBinding> Bindings => null;
}

using System.Collections.ObjectModel;

namespace System.Linq.Expressions;

internal abstract class ExpressionVisitor
{
	protected virtual void Visit(Expression expression)
	{
	}

	protected virtual void VisitBinding(MemberBinding binding)
	{
	}

	protected virtual void VisitElementInitializer(ElementInit initializer)
	{
	}

	protected virtual void VisitUnary(UnaryExpression unary)
	{
	}

	protected virtual void VisitBinary(BinaryExpression binary)
	{
	}

	protected virtual void VisitTypeIs(TypeBinaryExpression type)
	{
	}

	protected virtual void VisitConstant(ConstantExpression constant)
	{
	}

	protected virtual void VisitConditional(ConditionalExpression conditional)
	{
	}

	protected virtual void VisitParameter(ParameterExpression parameter)
	{
	}

	protected virtual void VisitMemberAccess(MemberExpression member)
	{
	}

	protected virtual void VisitMethodCall(MethodCallExpression methodCall)
	{
	}

	protected virtual void VisitList<T>(ReadOnlyCollection<T> list, Action<T> visitor)
	{
	}

	protected virtual void VisitExpressionList(ReadOnlyCollection<Expression> list)
	{
	}

	protected virtual void VisitMemberAssignment(MemberAssignment assignment)
	{
	}

	protected virtual void VisitMemberMemberBinding(MemberMemberBinding binding)
	{
	}

	protected virtual void VisitMemberListBinding(MemberListBinding binding)
	{
	}

	protected virtual void VisitBindingList(ReadOnlyCollection<MemberBinding> list)
	{
	}

	protected virtual void VisitElementInitializerList(ReadOnlyCollection<ElementInit> list)
	{
	}

	protected virtual void VisitLambda(LambdaExpression lambda)
	{
	}

	protected virtual void VisitNew(NewExpression nex)
	{
	}

	protected virtual void VisitMemberInit(MemberInitExpression init)
	{
	}

	protected virtual void VisitListInit(ListInitExpression init)
	{
	}

	protected virtual void VisitNewArray(NewArrayExpression newArray)
	{
	}

	protected virtual void VisitInvocation(InvocationExpression invocation)
	{
	}
}

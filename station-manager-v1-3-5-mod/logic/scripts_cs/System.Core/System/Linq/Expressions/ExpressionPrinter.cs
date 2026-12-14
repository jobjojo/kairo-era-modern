using System.Collections.ObjectModel;
using System.Text;

namespace System.Linq.Expressions;

internal class ExpressionPrinter : ExpressionVisitor
{
	private StringBuilder builder;

	private ExpressionPrinter(StringBuilder builder)
	{
	}

	private ExpressionPrinter()
	{
	}

	public static string ToString(Expression expression)
	{
		return null;
	}

	public static string ToString(ElementInit init)
	{
		return null;
	}

	public static string ToString(MemberBinding binding)
	{
		return null;
	}

	private void Print(string str)
	{
	}

	private void Print(object obj)
	{
	}

	private void Print(string str, params object[] objs)
	{
	}

	protected override void VisitElementInitializer(ElementInit initializer)
	{
	}

	protected override void VisitUnary(UnaryExpression unary)
	{
	}

	private static string OperatorToString(BinaryExpression binary)
	{
		return null;
	}

	private static bool IsBoolean(Expression expression)
	{
		return false;
	}

	private void PrintArrayIndex(BinaryExpression index)
	{
	}

	protected override void VisitBinary(BinaryExpression binary)
	{
	}

	protected override void VisitTypeIs(TypeBinaryExpression type)
	{
	}

	protected override void VisitConstant(ConstantExpression constant)
	{
	}

	private static bool HasStringRepresentation(object obj)
	{
		return false;
	}

	protected override void VisitConditional(ConditionalExpression conditional)
	{
	}

	protected override void VisitParameter(ParameterExpression parameter)
	{
	}

	protected override void VisitMemberAccess(MemberExpression access)
	{
	}

	protected override void VisitMethodCall(MethodCallExpression call)
	{
	}

	protected override void VisitMemberAssignment(MemberAssignment assignment)
	{
	}

	protected override void VisitMemberMemberBinding(MemberMemberBinding binding)
	{
	}

	protected override void VisitMemberListBinding(MemberListBinding binding)
	{
	}

	protected override void VisitList<T>(ReadOnlyCollection<T> list, Action<T> visitor)
	{
	}

	protected override void VisitLambda(LambdaExpression lambda)
	{
	}

	protected override void VisitNew(NewExpression nex)
	{
	}

	protected override void VisitMemberInit(MemberInitExpression init)
	{
	}

	protected override void VisitListInit(ListInitExpression init)
	{
	}

	protected override void VisitNewArray(NewArrayExpression newArray)
	{
	}

	protected override void VisitInvocation(InvocationExpression invocation)
	{
	}
}

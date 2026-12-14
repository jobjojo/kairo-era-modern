using System.Dynamic.Utils;
using System.Reflection;

namespace System.Linq.Expressions;

public abstract class Expression
{
	internal class LambdaExpressionProxy
	{
	}

	internal class MemberExpressionProxy
	{
	}

	private static readonly CacheDict<Type, MethodInfo> s_lambdaDelegateCache;
}
public class Expression<TDelegate> : LambdaExpression
{
}

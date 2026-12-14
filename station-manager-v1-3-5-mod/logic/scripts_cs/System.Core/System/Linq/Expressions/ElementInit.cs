using System.Collections.ObjectModel;
using System.Reflection;

namespace System.Linq.Expressions;

public sealed class ElementInit
{
	private MethodInfo add_method;

	private ReadOnlyCollection<Expression> arguments;

	public MethodInfo AddMethod => null;

	public ReadOnlyCollection<Expression> Arguments => null;

	public override string ToString()
	{
		return null;
	}
}

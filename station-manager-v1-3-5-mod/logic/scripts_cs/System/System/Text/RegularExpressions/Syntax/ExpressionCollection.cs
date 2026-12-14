using System.Collections;

namespace System.Text.RegularExpressions.Syntax;

internal class ExpressionCollection : CollectionBase
{
	// C# has no syntax for parameterized property 'Item'.
	public Expression get_Item(int i)
	{
		return null;
	}

	public void set_Item(int i, Expression value)
	{
	}

	public void Add(Expression e)
	{
	}

	protected override void OnValidate(object o)
	{
	}
}

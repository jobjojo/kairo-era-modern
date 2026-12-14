namespace System.Text.RegularExpressions.Syntax;

internal abstract class Assertion : CompositeExpression
{
	public Expression TrueExpression
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Expression FalseExpression
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Assertion()
	{
	}

	public override void GetWidth(out int min, out int max)
	{
		min = default;
		max = default;
	}
}

namespace System.Text.RegularExpressions.Syntax;

internal class CaptureAssertion : Assertion
{
	private ExpressionAssertion alternate;

	private CapturingGroup group;

	private Literal literal;

	public CapturingGroup CapturingGroup
	{
		set
		{
		}
	}

	private ExpressionAssertion Alternate => null;

	public CaptureAssertion(Literal l)
	{
	}

	public override void Compile(ICompiler cmp, bool reverse)
	{
	}

	public override bool IsComplex()
	{
		return false;
	}
}

namespace System.Text.RegularExpressions.Syntax;

internal class Reference : Expression
{
	private CapturingGroup group;

	private bool ignore;

	public CapturingGroup CapturingGroup
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IgnoreCase => false;

	public Reference(bool ignore)
	{
	}

	public override void Compile(ICompiler cmp, bool reverse)
	{
	}

	public override void GetWidth(out int min, out int max)
	{
		min = default;
		max = default;
	}

	public override bool IsComplex()
	{
		return false;
	}
}

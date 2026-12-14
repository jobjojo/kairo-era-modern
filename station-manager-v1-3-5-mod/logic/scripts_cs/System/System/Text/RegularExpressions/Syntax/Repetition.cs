namespace System.Text.RegularExpressions.Syntax;

internal class Repetition : CompositeExpression
{
	private int min;

	private int max;

	private bool lazy;

	public Expression Expression
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Minimum => 0;

	public Repetition(int min, int max, bool lazy)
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

	public override AnchorInfo GetAnchorInfo(bool reverse)
	{
		return null;
	}
}

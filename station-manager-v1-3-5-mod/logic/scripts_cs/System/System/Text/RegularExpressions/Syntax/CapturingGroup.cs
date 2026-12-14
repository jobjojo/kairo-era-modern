namespace System.Text.RegularExpressions.Syntax;

internal class CapturingGroup : Group, IComparable
{
	private int gid;

	private string name;

	public int Index
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public string Name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsNamed => false;

	public override void Compile(ICompiler cmp, bool reverse)
	{
	}

	public override bool IsComplex()
	{
		return false;
	}

	public int CompareTo(object other)
	{
		return 0;
	}
}

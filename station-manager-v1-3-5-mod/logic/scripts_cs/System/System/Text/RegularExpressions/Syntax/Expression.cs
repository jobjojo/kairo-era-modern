namespace System.Text.RegularExpressions.Syntax;

internal abstract class Expression
{
	public abstract void Compile(ICompiler cmp, bool reverse);

	public abstract void GetWidth(out int min, out int max);

	public int GetFixedWidth()
	{
		return 0;
	}

	public virtual AnchorInfo GetAnchorInfo(bool reverse)
	{
		return null;
	}

	public abstract bool IsComplex();
}

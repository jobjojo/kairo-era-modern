using System.Collections;

namespace System.Text.RegularExpressions.Syntax;

internal class BackslashNumber : Reference
{
	private string literal;

	private bool ecma;

	public BackslashNumber(bool ignore, bool ecma)
		: base(ignore: false)
	{
	}

	public bool ResolveReference(string num_str, Hashtable groups)
	{
		return false;
	}

	public override void Compile(ICompiler cmp, bool reverse)
	{
	}
}

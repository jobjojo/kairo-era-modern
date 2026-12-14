namespace System.Text.RegularExpressions;

internal class ReplacementEvaluator
{
	private Regex regex;

	private int n_pieces;

	private int[] pieces;

	private string replacement;

	public bool NeedsGroupsOrCaptures => false;

	public ReplacementEvaluator(Regex regex, string replacement)
	{
	}

	public string Evaluate(Match match)
	{
		return null;
	}

	public void EvaluateAppend(Match match, StringBuilder sb)
	{
	}

	private void Ensure(int size)
	{
	}

	private void AddFromReplacement(int start, int end)
	{
	}

	private void AddInt(int i)
	{
	}

	private void Compile()
	{
	}

	private int CompileTerm(ref int ptr)
	{
		return 0;
	}
}

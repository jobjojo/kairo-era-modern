namespace System.Text.RegularExpressions;

internal abstract class BaseMachine : IMachine
{
	internal delegate void MatchAppendEvaluator(Match match, StringBuilder sb);

	protected bool needs_groups_or_captures;

	public virtual string Replace(Regex regex, string input, string replacement, int count, int startat)
	{
		return null;
	}

	public virtual Match Scan(Regex regex, string text, int start, int end)
	{
		return null;
	}

	internal string LTRReplace(Regex regex, string input, MatchAppendEvaluator evaluator, int count, int startat)
	{
		return null;
	}

	internal string LTRReplace(Regex regex, string input, MatchAppendEvaluator evaluator, int count, int startat, bool needs_groups_or_captures)
	{
		return null;
	}

	internal string RTLReplace(Regex regex, string input, MatchEvaluator evaluator, int count, int startat)
	{
		return null;
	}
}

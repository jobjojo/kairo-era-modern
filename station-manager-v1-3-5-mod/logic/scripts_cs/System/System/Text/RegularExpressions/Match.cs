namespace System.Text.RegularExpressions;

[Serializable]
public class Match : Group
{
	private Regex regex;

	private IMachine machine;

	private int text_length;

	private GroupCollection groups;

	private static Match empty;

	public static Match Empty => null;

	public virtual GroupCollection Groups => null;

	internal Regex Regex => null;

	private Match()
		: base(null, 0, 0, 0)
	{
	}

	internal Match(Regex regex, IMachine machine, string text, int text_length, int n_groups, int index, int length)
		: base(null, 0, 0, 0)
	{
	}

	internal Match(Regex regex, IMachine machine, string text, int text_length, int n_groups, int index, int length, int n_caps)
		: base(null, 0, 0, 0)
	{
	}

	public Match NextMatch()
	{
		return null;
	}
}

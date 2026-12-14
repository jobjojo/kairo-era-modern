using System.Collections;

namespace System.Text.RegularExpressions.Syntax;

internal class Parser
{
	private string pattern;

	private int ptr;

	private ArrayList caps;

	private Hashtable refs;

	private int num_groups;

	private int gap;

	public static int ParseDecimal(string str, ref int ptr)
	{
		return 0;
	}

	public static int ParseOctal(string str, ref int ptr)
	{
		return 0;
	}

	public static int ParseHex(string str, ref int ptr, int digits)
	{
		return 0;
	}

	public static int ParseNumber(string str, ref int ptr, int b, int min, int max)
	{
		return 0;
	}

	public static string ParseName(string str, ref int ptr)
	{
		return null;
	}

	public RegularExpression ParseRegularExpression(string pattern, RegexOptions options)
	{
		return null;
	}

	public int GetMapping(Hashtable mapping)
	{
		return 0;
	}

	private void ParseGroup(Group group, RegexOptions options, Assertion assertion)
	{
	}

	private Expression ParseGroupingConstruct(ref RegexOptions options)
	{
		return null;
	}

	private bool ParseAssertionType(ExpressionAssertion assertion)
	{
		return false;
	}

	private void ParseOptions(ref RegexOptions options, bool negate)
	{
	}

	private Expression ParseCharacterClass(RegexOptions options)
	{
		return null;
	}

	private bool ParseRepetitionBounds(out int min, out int max, RegexOptions options)
	{
		min = default;
		max = default;
		return false;
	}

	private Category ParseUnicodeCategory()
	{
		return Category.None;
	}

	private Expression ParseSpecial(RegexOptions options)
	{
		return null;
	}

	private int ParseEscape()
	{
		return 0;
	}

	private string ParseName()
	{
		return null;
	}

	private static bool IsNameChar(char c)
	{
		return false;
	}

	private int ParseNumber(int b, int min, int max)
	{
		return 0;
	}

	private static int ParseDigit(char c, int b, int n)
	{
		return 0;
	}

	private void ConsumeWhitespace(bool ignore)
	{
	}

	private void ResolveReferences()
	{
	}

	private void HandleExplicitNumericGroups(ArrayList explicit_numeric_groups)
	{
	}

	private static bool IsIgnoreCase(RegexOptions options)
	{
		return false;
	}

	private static bool IsMultiline(RegexOptions options)
	{
		return false;
	}

	private static bool IsExplicitCapture(RegexOptions options)
	{
		return false;
	}

	private static bool IsSingleline(RegexOptions options)
	{
		return false;
	}

	private static bool IsIgnorePatternWhitespace(RegexOptions options)
	{
		return false;
	}

	private static bool IsECMAScript(RegexOptions options)
	{
		return false;
	}

	private ArgumentException NewParseException(string msg)
	{
		return null;
	}
}

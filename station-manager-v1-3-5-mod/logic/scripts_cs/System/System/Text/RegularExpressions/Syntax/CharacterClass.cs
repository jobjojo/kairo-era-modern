using System.Collections;

namespace System.Text.RegularExpressions.Syntax;

internal class CharacterClass : Expression
{
	private static Interval upper_case_characters;

	private bool negate;

	private bool ignore;

	private BitArray pos_cats;

	private BitArray neg_cats;

	private IntervalCollection intervals;

	public CharacterClass(bool negate, bool ignore)
	{
	}

	public CharacterClass(Category cat, bool negate)
	{
	}

	public void AddCategory(Category cat, bool negate)
	{
	}

	public void AddCharacter(char c)
	{
	}

	public void AddRange(char lo, char hi)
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

	private static double GetIntervalCost(Interval i)
	{
		return 0.0;
	}
}

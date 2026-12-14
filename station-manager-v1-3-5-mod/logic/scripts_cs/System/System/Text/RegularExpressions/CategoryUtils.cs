using System.Globalization;

namespace System.Text.RegularExpressions;

internal class CategoryUtils
{
	public static Category CategoryFromName(string name)
	{
		return Category.None;
	}

	public static bool IsCategory(Category cat, char c)
	{
		return false;
	}

	private static bool IsCategory(UnicodeCategory uc, char c)
	{
		return false;
	}
}

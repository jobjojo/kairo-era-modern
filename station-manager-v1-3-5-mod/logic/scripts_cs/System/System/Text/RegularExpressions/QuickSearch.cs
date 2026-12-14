using System.Collections;

namespace System.Text.RegularExpressions;

internal class QuickSearch
{
	private string str;

	private int len;

	private bool ignore;

	private bool reverse;

	private byte[] shift;

	private Hashtable shiftExtended;

	private static readonly int THRESHOLD;

	public int Length => 0;

	public QuickSearch(string str, bool ignore, bool reverse)
	{
	}

	public int Search(string text, int start, int end)
	{
		return 0;
	}

	private void SetupShiftTable()
	{
	}

	private int GetShiftDistance(char c)
	{
		return 0;
	}

	private char GetChar(char c)
	{
		return '\0';
	}
}

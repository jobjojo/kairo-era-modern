namespace System.Text.RegularExpressions;

[Serializable]
public class Capture
{
	internal int index;

	internal int length;

	internal string text;

	public int Index => 0;

	public int Length => 0;

	public string Value => null;

	internal string Text => null;

	internal Capture(string text)
	{
	}

	internal Capture(string text, int index, int length)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

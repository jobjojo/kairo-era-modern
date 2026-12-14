namespace System.Text.RegularExpressions;

[Serializable]
public class Group : Capture
{
	internal static Group Fail;

	private bool success;

	private CaptureCollection captures;

	public CaptureCollection Captures => null;

	public bool Success => false;

	internal Group(string text, int index, int length, int n_caps)
		: base(null)
	{
	}

	internal Group(string text, int index, int length)
		: base(null)
	{
	}

	internal Group()
		: base(null)
	{
	}
}

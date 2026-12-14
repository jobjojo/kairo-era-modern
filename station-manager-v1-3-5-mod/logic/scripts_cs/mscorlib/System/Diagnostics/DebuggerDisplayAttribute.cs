namespace System.Diagnostics;

public sealed class DebuggerDisplayAttribute : Attribute
{
	private string value;

	private string type;

	private string name;

	public string Name
	{
		set
		{
		}
	}

	public DebuggerDisplayAttribute(string value)
	{
	}
}

namespace System.ComponentModel;

public sealed class BrowsableAttribute : Attribute
{
	private bool browsable;

	public static readonly BrowsableAttribute Default;

	public static readonly BrowsableAttribute No;

	public static readonly BrowsableAttribute Yes;

	public bool Browsable => false;

	public BrowsableAttribute(bool browsable)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

namespace System.ComponentModel;

public sealed class NotifyParentPropertyAttribute : Attribute
{
	private bool notifyParent;

	public static readonly NotifyParentPropertyAttribute Default;

	public static readonly NotifyParentPropertyAttribute No;

	public static readonly NotifyParentPropertyAttribute Yes;

	public bool NotifyParent => false;

	public NotifyParentPropertyAttribute(bool notifyParent)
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

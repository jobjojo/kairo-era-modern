namespace System.ComponentModel;

public sealed class DefaultEventAttribute : Attribute
{
	private string eventName;

	public static readonly DefaultEventAttribute Default;

	public DefaultEventAttribute(string name)
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

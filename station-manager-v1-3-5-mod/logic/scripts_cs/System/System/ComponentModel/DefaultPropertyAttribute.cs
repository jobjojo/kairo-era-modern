namespace System.ComponentModel;

public sealed class DefaultPropertyAttribute : Attribute
{
	private string property_name;

	public static readonly DefaultPropertyAttribute Default;

	public string Name => null;

	public DefaultPropertyAttribute(string name)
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

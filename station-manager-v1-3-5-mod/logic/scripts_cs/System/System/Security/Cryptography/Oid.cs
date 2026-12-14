namespace System.Security.Cryptography;

public sealed class Oid
{
	private string _value;

	private string _name;

	public string FriendlyName => null;

	public string Value => null;

	public Oid()
	{
	}

	public Oid(string oid)
	{
	}

	public Oid(string value, string friendlyName)
	{
	}

	public Oid(Oid oid)
	{
	}

	private string GetName(string oid)
	{
		return null;
	}
}

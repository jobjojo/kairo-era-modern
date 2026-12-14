namespace System.Reflection;

[Serializable]
public struct CustomAttributeTypedArgument
{
	private Type argumentType;

	private object value;

	public override string ToString()
	{
		return null;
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

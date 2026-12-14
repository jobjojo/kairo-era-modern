namespace System.Reflection;

[Serializable]
public struct CustomAttributeNamedArgument
{
	private CustomAttributeTypedArgument typedArgument;

	private MemberInfo memberInfo;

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

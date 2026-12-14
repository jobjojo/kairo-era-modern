using System.Collections.Generic;

namespace System.Reflection;

[Serializable]
public sealed class CustomAttributeData
{
	private ConstructorInfo ctorInfo;

	private IList<CustomAttributeTypedArgument> ctorArgs;

	private IList<CustomAttributeNamedArgument> namedArgs;

	public ConstructorInfo Constructor => null;

	public IList<CustomAttributeTypedArgument> ConstructorArguments => null;

	public IList<CustomAttributeNamedArgument> NamedArguments => null;

	internal CustomAttributeData(ConstructorInfo ctorInfo, object[] ctorArgs, object[] namedArgs)
	{
	}

	public static IList<CustomAttributeData> GetCustomAttributes(Assembly target)
	{
		return null;
	}

	public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target)
	{
		return null;
	}

	public static IList<CustomAttributeData> GetCustomAttributes(Module target)
	{
		return null;
	}

	public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	private static T[] UnboxValues<T>(object[] values)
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

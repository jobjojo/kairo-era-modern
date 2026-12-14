using System.Reflection;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
public abstract class Attribute : _Attribute
{
	private static void CheckParameters(object element, Type attributeType)
	{
	}

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType)
	{
		return null;
	}

	public static Attribute GetCustomAttribute(MemberInfo element, Type attributeType, bool inherit)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool IsDefined(ParameterInfo element, Type attributeType)
	{
		return false;
	}

	public static bool IsDefined(MemberInfo element, Type attributeType)
	{
		return false;
	}

	public static bool IsDefined(MemberInfo element, Type attributeType, bool inherit)
	{
		return false;
	}

	public static bool IsDefined(ParameterInfo element, Type attributeType, bool inherit)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}
}

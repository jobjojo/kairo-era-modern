using System.Collections.Generic;
using System.Reflection;

namespace System;

internal class MonoCustomAttrs
{
	private class AttributeInfo
	{
		private AttributeUsageAttribute _usage;

		private int _inheritanceLevel;

		public AttributeUsageAttribute Usage => null;

		public int InheritanceLevel => 0;

		public AttributeInfo(AttributeUsageAttribute usage, int inheritanceLevel)
		{
		}
	}

	private static Assembly corlib;

	private static readonly Type AttributeUsageType;

	private static readonly AttributeUsageAttribute DefaultAttributeUsage;

	private static bool IsUserCattrProvider(object obj)
	{
		return false;
	}

	internal static object[] GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs)
	{
		return null;
	}

	internal static object[] GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType)
	{
		return null;
	}

	internal static object[] GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType)
	{
		return null;
	}

	internal static Attribute GetCustomAttribute(ICustomAttributeProvider obj, Type attributeType, bool inherit)
	{
		return null;
	}

	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit)
	{
		return null;
	}

	internal static object[] GetCustomAttributes(ICustomAttributeProvider obj, bool inherit)
	{
		return null;
	}

	private static CustomAttributeData[] GetCustomAttributesDataInternal(ICustomAttributeProvider obj)
	{
		return null;
	}

	internal static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj)
	{
		return null;
	}

	internal static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit)
	{
		return false;
	}

	internal static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType)
	{
		return false;
	}

	private static PropertyInfo GetBasePropertyDefinition(PropertyInfo property)
	{
		return null;
	}

	private static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj)
	{
		return null;
	}

	private static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType)
	{
		return null;
	}
}

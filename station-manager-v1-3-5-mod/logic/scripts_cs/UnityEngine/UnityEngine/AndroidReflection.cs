using System;

namespace UnityEngine;

internal class AndroidReflection
{
	private static IntPtr s_ReflectionHelperClass;

	private static IntPtr s_ReflectionHelperGetConstructorID;

	private static IntPtr s_ReflectionHelperGetMethodID;

	private static IntPtr s_ReflectionHelperGetFieldID;

	private static IntPtr s_ReflectionHelperNewProxyInstance;

	public static bool IsPrimitive(Type t)
	{
		return false;
	}

	public static bool IsAssignableFrom(Type t, Type from)
	{
		return false;
	}

	private static IntPtr GetStaticMethodID(string clazz, string methodName, string signature)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetConstructorMember(IntPtr jclass, string signature)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr GetFieldMember(IntPtr jclass, string fieldName, string signature, bool isStatic)
	{
		return (IntPtr)0;
	}

	public static IntPtr NewProxyInstance(int delegateHandle, IntPtr interfaze)
	{
		return (IntPtr)0;
	}
}

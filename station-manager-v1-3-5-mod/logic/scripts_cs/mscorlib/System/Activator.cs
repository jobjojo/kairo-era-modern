using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System;

public sealed class Activator : _Activator
{
	public static T CreateInstance<T>()
	{
		return default;
	}

	public static object CreateInstance(Type type)
	{
		return null;
	}

	public static object CreateInstance(Type type, params object[] args)
	{
		return null;
	}

	public static object CreateInstance(Type type, object[] args, object[] activationAttributes)
	{
		return null;
	}

	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes)
	{
		return null;
	}

	public static object CreateInstance(Type type, bool nonPublic)
	{
		return null;
	}

	private static void CheckType(Type type)
	{
	}

	private static void CheckAbstractType(Type type)
	{
	}

	internal static object CreateInstanceInternal(Type type)
	{
		return null;
	}
}

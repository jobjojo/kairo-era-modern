using System;
using System.Reflection;

namespace UnityEngineInternal;

internal static class NetFxCoreExtensions
{
	public static Delegate CreateDelegate(this MethodInfo self, Type delegateType, object target)
	{
		return null;
	}

	public static MethodInfo GetMethodInfo(this Delegate self)
	{
		return null;
	}
}

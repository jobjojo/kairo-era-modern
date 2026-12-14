using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class MethodBase : MemberInfo, _MethodBase
{
	public abstract RuntimeMethodHandle MethodHandle { get; }

	public abstract MethodAttributes Attributes { get; }

	public virtual CallingConventions CallingConvention => (CallingConventions)0;

	public bool IsPublic => false;

	public bool IsStatic => false;

	public bool IsVirtual => false;

	public bool IsAbstract => false;

	public virtual bool ContainsGenericParameters => false;

	public virtual bool IsGenericMethodDefinition => false;

	public virtual bool IsGenericMethod => false;

	internal static MethodBase GetMethodFromHandleNoGenericCheck(RuntimeMethodHandle handle)
	{
		return null;
	}

	private static MethodBase GetMethodFromIntPtr(IntPtr handle, IntPtr declaringType)
	{
		return null;
	}

	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle)
	{
		return null;
	}

	private static MethodBase GetMethodFromHandleInternalType(IntPtr method_handle, IntPtr type_handle)
	{
		return null;
	}

	public abstract ParameterInfo[] GetParameters();

	internal virtual int GetParameterCount()
	{
		return 0;
	}

	[DebuggerStepThrough]
	[DebuggerHidden]
	public object Invoke(object obj, object[] parameters)
	{
		return null;
	}

	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);

	internal virtual int get_next_table_index(object obj, int table, bool inc)
	{
		return 0;
	}

	public virtual Type[] GetGenericArguments()
	{
		return null;
	}
}

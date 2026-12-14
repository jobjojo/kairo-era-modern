using System.Diagnostics;
using System.Globalization;
using System.Reflection.Emit;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class FieldInfo : MemberInfo, _FieldInfo
{
	public abstract FieldAttributes Attributes { get; }

	public abstract RuntimeFieldHandle FieldHandle { get; }

	public abstract Type FieldType { get; }

	public override MemberTypes MemberType => (MemberTypes)0;

	public bool IsLiteral => false;

	public bool IsStatic => false;

	public bool IsInitOnly => false;

	public bool IsPublic => false;

	public bool IsNotSerialized => false;

	internal virtual UnmanagedMarshal UMarshal => null;

	public abstract object GetValue(object obj);

	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

	[DebuggerStepThrough]
	[DebuggerHidden]
	public void SetValue(object obj, object value)
	{
	}

	private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle)
	{
		return null;
	}

	public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
	{
		return null;
	}

	internal virtual int GetFieldOffset()
	{
		return 0;
	}

	private UnmanagedMarshal GetUnmanagedMarshal()
	{
		return null;
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}
}

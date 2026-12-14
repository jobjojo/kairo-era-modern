using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class PropertyInfo : MemberInfo, _PropertyInfo
{
	public abstract PropertyAttributes Attributes { get; }

	public abstract bool CanRead { get; }

	public abstract bool CanWrite { get; }

	public override MemberTypes MemberType => (MemberTypes)0;

	public abstract Type PropertyType { get; }

	public abstract MethodInfo[] GetAccessors(bool nonPublic);

	public abstract MethodInfo GetGetMethod(bool nonPublic);

	public abstract ParameterInfo[] GetIndexParameters();

	public abstract MethodInfo GetSetMethod(bool nonPublic);

	[DebuggerStepThrough]
	[DebuggerHidden]
	public virtual object GetValue(object obj, object[] index)
	{
		return null;
	}

	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	[DebuggerHidden]
	[DebuggerStepThrough]
	public virtual void SetValue(object obj, object value, object[] index)
	{
	}

	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

	public virtual Type[] GetOptionalCustomModifiers()
	{
		return null;
	}

	public virtual Type[] GetRequiredCustomModifiers()
	{
		return null;
	}
}

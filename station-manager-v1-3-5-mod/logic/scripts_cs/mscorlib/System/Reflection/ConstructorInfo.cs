using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class ConstructorInfo : MethodBase, _ConstructorInfo
{
	public static readonly string ConstructorName;

	public static readonly string TypeConstructorName;

	public override MemberTypes MemberType => (MemberTypes)0;

	[DebuggerStepThrough]
	[DebuggerHidden]
	public object Invoke(object[] parameters)
	{
		return null;
	}

	public abstract object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture);
}

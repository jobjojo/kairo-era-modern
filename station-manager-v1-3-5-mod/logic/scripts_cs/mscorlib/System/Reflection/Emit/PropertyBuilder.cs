using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public sealed class PropertyBuilder : PropertyInfo, _PropertyBuilder
{
	private PropertyAttributes attrs;

	private string name;

	private Type type;

	private MethodBuilder set_method;

	private MethodBuilder get_method;

	internal TypeBuilder typeb;

	public override PropertyAttributes Attributes => PropertyAttributes.None;

	public override bool CanRead => false;

	public override bool CanWrite => false;

	public override Type DeclaringType => null;

	public override string Name => null;

	public override Type PropertyType => null;

	public override Type ReflectedType => null;

	public override Module Module => null;

	public override MethodInfo[] GetAccessors(bool nonPublic)
	{
		return null;
	}

	public override object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public override MethodInfo GetGetMethod(bool nonPublic)
	{
		return null;
	}

	public override ParameterInfo[] GetIndexParameters()
	{
		return null;
	}

	public override MethodInfo GetSetMethod(bool nonPublic)
	{
		return null;
	}

	public override object GetValue(object obj, object[] index)
	{
		return null;
	}

	public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public override void SetValue(object obj, object value, object[] index)
	{
	}

	public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
	{
	}

	private Exception not_supported()
	{
		return null;
	}
}

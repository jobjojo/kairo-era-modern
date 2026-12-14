using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public sealed class FieldBuilder : FieldInfo, _FieldBuilder
{
	private FieldAttributes attrs;

	private Type type;

	private string name;

	internal TypeBuilder typeb;

	private UnmanagedMarshal marshal_info;

	public override FieldAttributes Attributes => FieldAttributes.PrivateScope;

	public override Type DeclaringType => null;

	public override RuntimeFieldHandle FieldHandle => default;

	public override Type FieldType => null;

	public override string Name => null;

	public override Type ReflectedType => null;

	internal override UnmanagedMarshal UMarshal => null;

	public override Module Module => null;

	public override object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public override object GetValue(object obj)
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	internal override int GetFieldOffset()
	{
		return 0;
	}

	public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
	{
	}

	private Exception CreateNotSupportedException()
	{
		return null;
	}
}

using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public sealed class MethodBuilder : MethodInfo, _MethodBuilder
{
	private Type rtype;

	internal Type[] parameters;

	private MethodAttributes attrs;

	private MethodImplAttributes iattrs;

	private string name;

	private byte[] code;

	private ILGenerator ilgen;

	private TypeBuilder type;

	internal ParameterBuilder[] pinfo;

	private MethodInfo override_method;

	private CallingConventions call_conv;

	internal GenericTypeParameterBuilder[] generic_params;

	public override bool ContainsGenericParameters => false;

	public override RuntimeMethodHandle MethodHandle => default;

	public override Type ReturnType => null;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	public override MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public override CallingConventions CallingConvention => (CallingConventions)0;

	public override bool IsGenericMethodDefinition => false;

	public override bool IsGenericMethod => false;

	public override Module Module => null;

	public override MethodInfo GetBaseDefinition()
	{
		return null;
	}

	public override ParameterInfo[] GetParameters()
	{
		return null;
	}

	internal override int GetParameterCount()
	{
		return 0;
	}

	public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
	{
		return null;
	}

	public override bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public override object[] GetCustomAttributes(bool inherit)
	{
		return null;
	}

	public override object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	internal void check_override()
	{
	}

	internal void fixup()
	{
	}

	public override string ToString()
	{
		return null;
	}

	[MonoTODO]
	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	internal override int get_next_table_index(object obj, int table, bool inc)
	{
		return 0;
	}

	private Exception NotSupported()
	{
		return null;
	}

	public override MethodInfo MakeGenericMethod(params Type[] typeArguments)
	{
		return null;
	}

	public override Type[] GetGenericArguments()
	{
		return null;
	}
}

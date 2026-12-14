using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public sealed class ConstructorBuilder : ConstructorInfo, _ConstructorBuilder
{
	private ILGenerator ilgen;

	internal Type[] parameters;

	private MethodAttributes attrs;

	private MethodImplAttributes iattrs;

	private int table_idx;

	private CallingConventions call_conv;

	private TypeBuilder type;

	internal ParameterBuilder[] pinfo;

	private bool init_locals;

	private Type[][] paramModReq;

	private Type[][] paramModOpt;

	[MonoTODO]
	public override CallingConventions CallingConvention => (CallingConventions)0;

	internal TypeBuilder TypeBuilder => null;

	public override RuntimeMethodHandle MethodHandle => default;

	public override MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	public override Module Module => null;

	private bool IsCompilerContext => false;

	internal ConstructorBuilder(TypeBuilder tb, MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes, Type[][] paramModReq, Type[][] paramModOpt)
	{
	}

	public override ParameterInfo[] GetParameters()
	{
		return null;
	}

	internal ParameterInfo[] GetParametersInternal()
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

	public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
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

	public ILGenerator GetILGenerator()
	{
		return null;
	}

	public ILGenerator GetILGenerator(int streamSize)
	{
		return null;
	}

	public MethodToken GetToken()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	internal void fixup()
	{
	}

	internal override int get_next_table_index(object obj, int table, bool inc)
	{
		return 0;
	}

	private Exception not_supported()
	{
		return null;
	}

	private Exception not_created()
	{
		return null;
	}
}

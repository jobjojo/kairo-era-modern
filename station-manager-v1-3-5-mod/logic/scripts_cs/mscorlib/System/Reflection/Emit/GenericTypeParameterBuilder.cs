using System.Globalization;

namespace System.Reflection.Emit;

public sealed class GenericTypeParameterBuilder : Type
{
	private TypeBuilder tbuilder;

	private MethodBuilder mbuilder;

	private string name;

	private Type base_type;

	public override Type UnderlyingSystemType => null;

	public override Assembly Assembly => null;

	public override string AssemblyQualifiedName => null;

	public override Type BaseType => null;

	public override string FullName => null;

	public override string Name => null;

	public override string Namespace => null;

	public override Module Module => null;

	public override Type DeclaringType => null;

	public override Type ReflectedType => null;

	public override RuntimeTypeHandle TypeHandle => default;

	public override bool ContainsGenericParameters => false;

	public override bool IsGenericParameter => false;

	public override bool IsGenericType => false;

	public override bool IsGenericTypeDefinition => false;

	public override bool IsSubclassOf(Type c)
	{
		return false;
	}

	protected override TypeAttributes GetAttributeFlagsImpl()
	{
		return TypeAttributes.NotPublic;
	}

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		return null;
	}

	public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public override FieldInfo GetField(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public override FieldInfo[] GetFields(BindingFlags bindingAttr)
	{
		return null;
	}

	public override Type GetInterface(string name, bool ignoreCase)
	{
		return null;
	}

	public override Type[] GetInterfaces()
	{
		return null;
	}

	public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
	{
		return null;
	}

	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
	{
		return null;
	}

	protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	protected override bool HasElementTypeImpl()
	{
		return false;
	}

	public override bool IsAssignableFrom(Type c)
	{
		return false;
	}

	public override bool IsInstanceOfType(object o)
	{
		return false;
	}

	protected override bool IsArrayImpl()
	{
		return false;
	}

	protected override bool IsByRefImpl()
	{
		return false;
	}

	protected override bool IsPointerImpl()
	{
		return false;
	}

	protected override bool IsPrimitiveImpl()
	{
		return false;
	}

	protected override bool IsValueTypeImpl()
	{
		return false;
	}

	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
	{
		return null;
	}

	public override Type GetElementType()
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

	public override Type[] GetGenericArguments()
	{
		return null;
	}

	public override Type GetGenericTypeDefinition()
	{
		return null;
	}

	private Exception not_supported()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	[MonoTODO]
	public override bool Equals(object o)
	{
		return false;
	}

	[MonoTODO]
	public override int GetHashCode()
	{
		return 0;
	}

	public override Type MakeByRefType()
	{
		return null;
	}

	[MonoTODO]
	public override Type MakeGenericType(params Type[] typeArguments)
	{
		return null;
	}
}

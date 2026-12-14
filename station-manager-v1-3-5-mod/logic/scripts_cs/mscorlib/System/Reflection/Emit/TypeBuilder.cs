using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public sealed class TypeBuilder : Type, _TypeBuilder
{
	private string tname;

	private string nspace;

	private Type parent;

	private Type nesting_type;

	internal Type[] interfaces;

	internal int num_methods;

	internal MethodBuilder[] methods;

	internal ConstructorBuilder[] ctors;

	internal PropertyBuilder[] properties;

	internal FieldBuilder[] fields;

	internal TypeAttributes attrs;

	private ModuleBuilder pmodule;

	private GenericTypeParameterBuilder[] generic_params;

	private Type created;

	private string fullname;

	private bool createTypeCalled;

	private Type underlying_type;

	public override Assembly Assembly => null;

	public override string AssemblyQualifiedName => null;

	public override Type BaseType => null;

	public override Type DeclaringType => null;

	public override Type UnderlyingSystemType => null;

	public override string FullName => null;

	public override Module Module => null;

	public override string Name => null;

	public override string Namespace => null;

	public override Type ReflectedType => null;

	public override RuntimeTypeHandle TypeHandle => default;

	internal bool IsCompilerContext => false;

	internal bool is_created => false;

	public override bool ContainsGenericParameters => false;

	public override bool IsGenericParameter => false;

	public override bool IsGenericTypeDefinition => false;

	public override bool IsGenericType => false;

	protected override TypeAttributes GetAttributeFlagsImpl()
	{
		return TypeAttributes.NotPublic;
	}

	private void setup_internal_class(TypeBuilder tb)
	{
	}

	private void create_generic_class()
	{
	}

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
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

	public ConstructorBuilder DefineConstructor(MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes)
	{
		return null;
	}

	public ConstructorBuilder DefineConstructor(MethodAttributes attributes, CallingConventions callingConvention, Type[] parameterTypes, Type[][] requiredCustomModifiers, Type[][] optionalCustomModifiers)
	{
		return null;
	}

	public ConstructorBuilder DefineDefaultConstructor(MethodAttributes attributes)
	{
		return null;
	}

	private Type create_runtime_class(TypeBuilder tb)
	{
		return null;
	}

	private bool is_nested_in(Type t)
	{
		return false;
	}

	private bool has_ctor_method()
	{
		return false;
	}

	public Type CreateType()
	{
		return null;
	}

	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		return null;
	}

	internal ConstructorInfo[] GetConstructorsInternal(BindingFlags bindingAttr)
	{
		return null;
	}

	public override Type GetElementType()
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

	private MethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, bool ignoreCase, Type reflected_type)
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

	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
	{
		return null;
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

	public override Type MakeByRefType()
	{
		return null;
	}

	[MonoTODO]
	public override Type MakeGenericType(params Type[] typeArguments)
	{
		return null;
	}

	public void SetParent(Type parent)
	{
	}

	internal int get_next_table_index(object obj, int table, bool inc)
	{
		return 0;
	}

	private Exception not_supported()
	{
		return null;
	}

	private void check_not_created()
	{
	}

	private void check_created()
	{
	}

	public override string ToString()
	{
		return null;
	}

	[MonoTODO]
	public override bool IsAssignableFrom(Type c)
	{
		return false;
	}

	[MonoTODO]
	public override bool IsSubclassOf(Type c)
	{
		return false;
	}

	[MonoTODO]
	internal bool IsAssignableTo(Type c)
	{
		return false;
	}

	public override Type[] GetGenericArguments()
	{
		return null;
	}

	public override Type GetGenericTypeDefinition()
	{
		return null;
	}
}

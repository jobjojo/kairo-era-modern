using System.Globalization;

namespace System.Reflection.Emit;

internal abstract class DerivedType : Type
{
	internal Type elementType;

	public override bool ContainsGenericParameters => false;

	public override Assembly Assembly => null;

	public override string AssemblyQualifiedName => null;

	public override string FullName => null;

	public override string Name => null;

	public override Module Module => null;

	public override string Namespace => null;

	public override RuntimeTypeHandle TypeHandle => default;

	public override Type UnderlyingSystemType => null;

	internal DerivedType(Type elementType)
	{
	}

	internal static void create_unmanaged_type(Type type)
	{
	}

	internal abstract string FormatName(string elementName);

	public override Type GetInterface(string name, bool ignoreCase)
	{
		return null;
	}

	public override Type[] GetInterfaces()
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

	protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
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

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	protected override TypeAttributes GetAttributeFlagsImpl()
	{
		return TypeAttributes.NotPublic;
	}

	protected override bool HasElementTypeImpl()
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

	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		return null;
	}

	public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
	{
		return null;
	}

	public override bool IsInstanceOfType(object o)
	{
		return false;
	}

	public override bool IsAssignableFrom(Type c)
	{
		return false;
	}

	public override Type MakeGenericType(params Type[] typeArguments)
	{
		return null;
	}

	public override Type MakeByRefType()
	{
		return null;
	}

	public override string ToString()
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
}

using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;

namespace System;

[Serializable]
internal class MonoType : Type, ISerializable
{
	[NonSerialized]
	private MonoTypeInfo type_info;

	public override Type UnderlyingSystemType => null;

	public override Assembly Assembly => null;

	public override string AssemblyQualifiedName => null;

	public override Type BaseType => null;

	public override string FullName => null;

	public override MemberTypes MemberType => (MemberTypes)0;

	public override string Name => null;

	public override string Namespace => null;

	public override Module Module => null;

	public override Type DeclaringType => null;

	public override Type ReflectedType => null;

	public override RuntimeTypeHandle TypeHandle => default;

	public override bool ContainsGenericParameters => false;

	public override bool IsGenericParameter => false;

	private static TypeAttributes get_attributes(Type type)
	{
		return TypeAttributes.NotPublic;
	}

	internal ConstructorInfo GetDefaultConstructor()
	{
		return null;
	}

	protected override TypeAttributes GetAttributeFlagsImpl()
	{
		return TypeAttributes.NotPublic;
	}

	protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	internal ConstructorInfo[] GetConstructors_internal(BindingFlags bindingAttr, Type reflected_type)
	{
		return null;
	}

	public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
	{
		return null;
	}

	private EventInfo InternalGetEvent(string name, BindingFlags bindingAttr)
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

	internal FieldInfo[] GetFields_internal(BindingFlags bindingAttr, Type reflected_type)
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

	internal MethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, bool ignoreCase, Type reflected_type)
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

	internal PropertyInfo[] GetPropertiesByName(string name, BindingFlags bindingAttr, bool icase, Type reflected_type)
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

	public override bool IsSubclassOf(Type type)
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

	private string getFullName(bool full_name, bool assembly_qualified)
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

	public override int GetArrayRank()
	{
		return 0;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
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

	private MethodBase CheckMethodSecurity(MethodBase mb)
	{
		return null;
	}

	private void ReorderParamArrayArguments(ref object[] args, MethodBase method)
	{
	}
}

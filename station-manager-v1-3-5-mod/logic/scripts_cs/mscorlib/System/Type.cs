using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System;

[Serializable]
public abstract class Type : MemberInfo, IReflect, _Type
{
	internal const BindingFlags DefaultBindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

	internal RuntimeTypeHandle _impl;

	public static readonly char Delimiter;

	public static readonly Type[] EmptyTypes;

	public static readonly MemberFilter FilterAttribute;

	public static readonly MemberFilter FilterName;

	public static readonly MemberFilter FilterNameIgnoreCase;

	public static readonly object Missing;

	public abstract Assembly Assembly { get; }

	public abstract string AssemblyQualifiedName { get; }

	public TypeAttributes Attributes => TypeAttributes.NotPublic;

	public abstract Type BaseType { get; }

	public override Type DeclaringType => null;

	public abstract string FullName { get; }

	public bool HasElementType => false;

	public bool IsAbstract => false;

	public bool IsArray => false;

	public bool IsByRef => false;

	public bool IsClass => false;

	public bool IsContextful => false;

	public bool IsEnum => false;

	public bool IsExplicitLayout => false;

	public bool IsInterface => false;

	public bool IsMarshalByRef => false;

	public bool IsPointer => false;

	public bool IsPrimitive => false;

	public bool IsSealed => false;

	public bool IsSerializable => false;

	public bool IsValueType => false;

	public override MemberTypes MemberType => (MemberTypes)0;

	public abstract override Module Module { get; }

	public abstract string Namespace { get; }

	public override Type ReflectedType => null;

	public virtual RuntimeTypeHandle TypeHandle => default;

	public abstract Type UnderlyingSystemType { get; }

	internal bool IsSystemType => false;

	public virtual bool ContainsGenericParameters => false;

	public virtual bool IsGenericTypeDefinition => false;

	public virtual bool IsGenericType => false;

	public virtual bool IsGenericParameter => false;

	public bool IsNested => false;

	private static bool FilterName_impl(MemberInfo m, object filterCriteria)
	{
		return false;
	}

	private static bool FilterNameIgnoreCase_impl(MemberInfo m, object filterCriteria)
	{
		return false;
	}

	private static bool FilterAttribute_impl(MemberInfo m, object filterCriteria)
	{
		return false;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(Type o)
	{
		return false;
	}

	internal bool EqualsInternal(Type type)
	{
		return false;
	}

	private static Type internal_from_handle(IntPtr handle)
	{
		return null;
	}

	private static Type internal_from_name(string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public static Type GetType(string typeName)
	{
		return null;
	}

	public static Type GetType(string typeName, bool throwOnError)
	{
		return null;
	}

	internal static TypeCode GetTypeCodeInternal(Type type)
	{
		return TypeCode.Empty;
	}

	public static TypeCode GetTypeCode(Type type)
	{
		return TypeCode.Empty;
	}

	public static Type GetTypeFromHandle(RuntimeTypeHandle handle)
	{
		return null;
	}

	public static RuntimeTypeHandle GetTypeHandle(object o)
	{
		return default;
	}

	internal static bool type_is_subtype_of(Type a, Type b, bool check_interfaces)
	{
		return false;
	}

	internal static bool type_is_assignable_from(Type a, Type b)
	{
		return false;
	}

	public virtual bool IsSubclassOf(Type c)
	{
		return false;
	}

	public Type GetInterface(string name)
	{
		return null;
	}

	public abstract Type GetInterface(string name, bool ignoreCase);

	public abstract Type[] GetInterfaces();

	public virtual bool IsAssignableFrom(Type c)
	{
		return false;
	}

	public virtual bool IsInstanceOfType(object o)
	{
		return false;
	}

	public virtual int GetArrayRank()
	{
		return 0;
	}

	public abstract Type GetElementType();

	public abstract EventInfo GetEvent(string name, BindingFlags bindingAttr);

	public FieldInfo GetField(string name)
	{
		return null;
	}

	public abstract FieldInfo GetField(string name, BindingFlags bindingAttr);

	public abstract FieldInfo[] GetFields(BindingFlags bindingAttr);

	public override int GetHashCode()
	{
		return 0;
	}

	public MethodInfo GetMethod(string name)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, Type[] types)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public MethodInfo GetMethod(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	protected abstract MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	public abstract MethodInfo[] GetMethods(BindingFlags bindingAttr);

	public abstract PropertyInfo[] GetProperties(BindingFlags bindingAttr);

	public PropertyInfo GetProperty(string name)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, Type returnType)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, Type returnType, Type[] types)
	{
		return null;
	}

	public PropertyInfo GetProperty(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	protected abstract PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers);

	protected abstract ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers);

	protected abstract TypeAttributes GetAttributeFlagsImpl();

	protected abstract bool HasElementTypeImpl();

	protected abstract bool IsArrayImpl();

	protected abstract bool IsByRefImpl();

	protected abstract bool IsPointerImpl();

	protected abstract bool IsPrimitiveImpl();

	internal static bool IsArrayImpl(Type type)
	{
		return false;
	}

	protected virtual bool IsValueTypeImpl()
	{
		return false;
	}

	protected virtual bool IsContextfulImpl()
	{
		return false;
	}

	protected virtual bool IsMarshalByRefImpl()
	{
		return false;
	}

	public ConstructorInfo GetConstructor(Type[] types)
	{
		return null;
	}

	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public ConstructorInfo GetConstructor(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
	{
		return null;
	}

	public ConstructorInfo[] GetConstructors()
	{
		return null;
	}

	public abstract ConstructorInfo[] GetConstructors(BindingFlags bindingAttr);

	public abstract object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters);

	public override string ToString()
	{
		return null;
	}

	public virtual Type[] GetGenericArguments()
	{
		return null;
	}

	internal Type GetGenericTypeDefinition_impl()
	{
		return null;
	}

	public virtual Type GetGenericTypeDefinition()
	{
		return null;
	}

	private static Type MakeGenericType(Type gt, Type[] types)
	{
		return null;
	}

	public virtual Type MakeGenericType(params Type[] typeArguments)
	{
		return null;
	}

	private Type make_byref_type()
	{
		return null;
	}

	public virtual Type MakeByRefType()
	{
		return null;
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}
}

using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
internal class MonoMethod : MethodInfo, ISerializable
{
	internal IntPtr mhandle;

	private string name;

	private Type reftype;

	public override Type ReturnType => null;

	public override RuntimeMethodHandle MethodHandle => default;

	public override MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public override CallingConventions CallingConvention => (CallingConventions)0;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

	public override bool IsGenericMethodDefinition => false;

	public override bool IsGenericMethod => false;

	public override bool ContainsGenericParameters => false;

	internal MonoMethod()
	{
	}

	internal static string get_name(MethodBase method)
	{
		return null;
	}

	internal static MonoMethod get_base_definition(MonoMethod method)
	{
		return null;
	}

	public override MethodInfo GetBaseDefinition()
	{
		return null;
	}

	public override ParameterInfo[] GetParameters()
	{
		return null;
	}

	internal object InternalInvoke(object obj, object[] parameters, out Exception exc)
	{
		exc = null;
		return null;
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

	internal static DllImportAttribute GetDllImportAttribute(IntPtr mhandle)
	{
		return null;
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}

	private static bool ShouldPrintFullName(Type type)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override MethodInfo MakeGenericMethod(Type[] methodInstantiation)
	{
		return null;
	}

	private MethodInfo MakeGenericMethod_impl(Type[] types)
	{
		return null;
	}

	public override Type[] GetGenericArguments()
	{
		return null;
	}
}

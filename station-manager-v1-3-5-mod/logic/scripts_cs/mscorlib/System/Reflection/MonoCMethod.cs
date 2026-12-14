using System.Globalization;
using System.Runtime.Serialization;

namespace System.Reflection;

internal class MonoCMethod : ConstructorInfo, ISerializable
{
	internal IntPtr mhandle;

	private string name;

	private Type reftype;

	public override RuntimeMethodHandle MethodHandle => default;

	public override MethodAttributes Attributes => MethodAttributes.PrivateScope;

	public override CallingConventions CallingConvention => (CallingConventions)0;

	public override Type ReflectedType => null;

	public override Type DeclaringType => null;

	public override string Name => null;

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

	public override string ToString()
	{
		return null;
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

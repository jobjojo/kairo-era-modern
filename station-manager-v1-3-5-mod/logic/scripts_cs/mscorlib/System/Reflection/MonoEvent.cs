using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
internal sealed class MonoEvent : EventInfo, ISerializable
{
	private IntPtr klass;

	private IntPtr handle;

	public override EventAttributes Attributes => EventAttributes.None;

	public override Type DeclaringType => null;

	public override Type ReflectedType => null;

	public override string Name => null;

	public override MethodInfo GetAddMethod(bool nonPublic)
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

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

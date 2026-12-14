using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public sealed class Pointer : ISerializable
{
	private unsafe void* data;

	private Type type;

	private Pointer()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

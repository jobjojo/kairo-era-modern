using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public sealed class Missing : ISerializable
{
	public static readonly Missing Value;

	internal Missing()
	{
	}

	[MonoTODO]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

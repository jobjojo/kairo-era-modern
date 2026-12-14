using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class ApplicationIdentity : ISerializable
{
	private string _fullName;

	[MonoTODO]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

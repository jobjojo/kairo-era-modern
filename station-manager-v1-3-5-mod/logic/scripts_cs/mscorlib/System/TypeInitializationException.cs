using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class TypeInitializationException : SystemException
{
	private string type_name;

	internal TypeInitializationException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

using System.Runtime.Serialization;

namespace System;

[Serializable]
public class NullReferenceException : SystemException
{
	private const int Result = -2147467261;

	public NullReferenceException()
	{
	}

	public NullReferenceException(string message)
	{
	}

	protected NullReferenceException(SerializationInfo info, StreamingContext context)
	{
	}
}

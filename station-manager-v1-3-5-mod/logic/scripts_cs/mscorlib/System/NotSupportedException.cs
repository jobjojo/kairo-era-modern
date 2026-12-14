using System.Runtime.Serialization;

namespace System;

[Serializable]
public class NotSupportedException : SystemException
{
	private const int Result = -2146233067;

	public NotSupportedException()
	{
	}

	public NotSupportedException(string message)
	{
	}

	protected NotSupportedException(SerializationInfo info, StreamingContext context)
	{
	}
}

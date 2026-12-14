using System.Runtime.Serialization;

namespace System;

[Serializable]
public class OutOfMemoryException : SystemException
{
	private const int Result = -2147024882;

	public OutOfMemoryException()
	{
	}

	public OutOfMemoryException(string message)
	{
	}

	protected OutOfMemoryException(SerializationInfo info, StreamingContext context)
	{
	}
}

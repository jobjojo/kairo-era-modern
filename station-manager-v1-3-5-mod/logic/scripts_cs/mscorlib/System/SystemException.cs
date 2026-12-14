using System.Runtime.Serialization;

namespace System;

[Serializable]
public class SystemException : Exception
{
	public SystemException()
	{
	}

	public SystemException(string message)
	{
	}

	protected SystemException(SerializationInfo info, StreamingContext context)
	{
	}

	public SystemException(string message, Exception innerException)
	{
	}
}

using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ApplicationException : Exception
{
	public ApplicationException()
	{
	}

	public ApplicationException(string message)
	{
	}

	protected ApplicationException(SerializationInfo info, StreamingContext context)
	{
	}
}

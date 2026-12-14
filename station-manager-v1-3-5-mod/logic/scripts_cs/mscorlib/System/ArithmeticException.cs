using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ArithmeticException : SystemException
{
	public ArithmeticException()
	{
	}

	public ArithmeticException(string message)
	{
	}

	protected ArithmeticException(SerializationInfo info, StreamingContext context)
	{
	}
}

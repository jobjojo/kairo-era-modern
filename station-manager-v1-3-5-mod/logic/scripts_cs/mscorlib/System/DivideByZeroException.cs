using System.Runtime.Serialization;

namespace System;

[Serializable]
public class DivideByZeroException : ArithmeticException
{
	private const int Result = -2147352558;

	public DivideByZeroException()
	{
	}

	protected DivideByZeroException(SerializationInfo info, StreamingContext context)
	{
	}
}

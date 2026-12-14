using System.Runtime.Serialization;

namespace System;

[Serializable]
public class MissingMethodException : MissingMemberException
{
	private const int Result = -2146233069;

	public override string Message => null;

	public MissingMethodException()
	{
	}

	public MissingMethodException(string message)
	{
	}

	protected MissingMethodException(SerializationInfo info, StreamingContext context)
	{
	}

	public MissingMethodException(string className, string methodName)
	{
	}
}

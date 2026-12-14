using System.Runtime.Serialization;

namespace System;

[Serializable]
public class MissingFieldException : MissingMemberException
{
	public override string Message => null;

	public MissingFieldException()
	{
	}

	public MissingFieldException(string message)
	{
	}

	protected MissingFieldException(SerializationInfo info, StreamingContext context)
	{
	}
}

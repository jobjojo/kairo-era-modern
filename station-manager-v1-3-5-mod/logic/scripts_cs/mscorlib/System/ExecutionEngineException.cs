using System.Runtime.Serialization;

namespace System;

[Serializable]
public sealed class ExecutionEngineException : SystemException
{
	public ExecutionEngineException()
	{
	}

	internal ExecutionEngineException(SerializationInfo info, StreamingContext context)
	{
	}
}

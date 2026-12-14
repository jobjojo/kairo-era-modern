using System.Runtime.Serialization;

namespace System;

[Serializable]
public class DllNotFoundException : TypeLoadException
{
	private const int Result = -2146233052;

	public DllNotFoundException()
	{
	}

	protected DllNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}

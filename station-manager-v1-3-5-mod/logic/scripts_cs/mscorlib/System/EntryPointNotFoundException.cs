using System.Runtime.Serialization;

namespace System;

[Serializable]
public class EntryPointNotFoundException : TypeLoadException
{
	private const int Result = -2146233053;

	public EntryPointNotFoundException()
	{
	}

	protected EntryPointNotFoundException(SerializationInfo info, StreamingContext context)
	{
	}
}

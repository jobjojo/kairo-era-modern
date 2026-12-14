using System.Runtime.Serialization;

namespace System;

[Serializable]
public class PlatformNotSupportedException : NotSupportedException
{
	private const int Result = -2146233031;

	public PlatformNotSupportedException()
	{
	}

	protected PlatformNotSupportedException(SerializationInfo info, StreamingContext context)
	{
	}
}

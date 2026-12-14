using System.Runtime.Serialization;

namespace System;

[Serializable]
public class InvalidTimeZoneException : Exception
{
	public InvalidTimeZoneException()
	{
	}

	public InvalidTimeZoneException(string message)
	{
	}

	protected InvalidTimeZoneException(SerializationInfo info, StreamingContext sc)
	{
	}
}

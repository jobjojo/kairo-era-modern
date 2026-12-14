using System;
using System.Runtime.Serialization;

namespace Mono.Security.Protocol.Tls;

[Serializable]
internal sealed class TlsException : Exception
{
	private Alert alert;

	public Alert Alert => null;

	internal TlsException(string message)
	{
	}

	internal TlsException(SerializationInfo info, StreamingContext context)
	{
	}

	internal TlsException(AlertLevel level, AlertDescription description)
	{
	}

	internal TlsException(AlertLevel level, AlertDescription description, string message)
	{
	}

	internal TlsException(AlertDescription description)
	{
	}

	internal TlsException(AlertDescription description, string message)
	{
	}
}

using System.Runtime.Serialization;

namespace System.Security.Cryptography;

[Serializable]
public class CryptographicUnexpectedOperationException : CryptographicException
{
	public CryptographicUnexpectedOperationException()
	{
	}

	public CryptographicUnexpectedOperationException(string message)
	{
	}

	public CryptographicUnexpectedOperationException(string message, Exception inner)
	{
	}

	public CryptographicUnexpectedOperationException(string format, string insert)
	{
	}

	protected CryptographicUnexpectedOperationException(SerializationInfo info, StreamingContext context)
	{
	}
}

namespace System.Runtime.Serialization;

[Serializable]
public class SerializationException : SystemException
{
	public SerializationException()
	{
	}

	public SerializationException(string message)
	{
	}

	public SerializationException(string message, Exception innerException)
	{
	}

	protected SerializationException(SerializationInfo info, StreamingContext context)
	{
	}
}

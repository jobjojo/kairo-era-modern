using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public class ThreadStateException : SystemException
{
	public ThreadStateException()
	{
	}

	protected ThreadStateException(SerializationInfo info, StreamingContext context)
	{
	}
}

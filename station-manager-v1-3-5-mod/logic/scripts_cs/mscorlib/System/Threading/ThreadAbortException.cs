using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public sealed class ThreadAbortException : SystemException
{
	private ThreadAbortException()
	{
	}

	private ThreadAbortException(SerializationInfo info, StreamingContext sc)
	{
	}
}

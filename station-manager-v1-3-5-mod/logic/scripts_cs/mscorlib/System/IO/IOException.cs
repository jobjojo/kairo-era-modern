using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class IOException : SystemException
{
	public IOException()
	{
	}

	public IOException(string message)
	{
	}

	public IOException(string message, Exception innerException)
	{
	}

	protected IOException(SerializationInfo info, StreamingContext context)
	{
	}

	public IOException(string message, int hresult)
	{
	}
}

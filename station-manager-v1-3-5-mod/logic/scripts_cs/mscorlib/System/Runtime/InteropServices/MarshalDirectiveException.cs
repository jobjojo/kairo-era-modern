using System.Runtime.Serialization;

namespace System.Runtime.InteropServices;

[Serializable]
public class MarshalDirectiveException : SystemException
{
	private const int ErrorCode = -2146233035;

	public MarshalDirectiveException()
	{
	}

	protected MarshalDirectiveException(SerializationInfo info, StreamingContext context)
	{
	}
}

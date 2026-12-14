using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public class TargetException : Exception
{
	public TargetException()
	{
	}

	public TargetException(string message)
	{
	}

	protected TargetException(SerializationInfo info, StreamingContext context)
	{
	}
}

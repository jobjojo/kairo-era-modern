using System.Runtime.Serialization;

namespace System;

[Serializable]
public class TypeLoadException : SystemException
{
	private const int Result = -2146233054;

	private string className;

	private string assemblyName;

	public override string Message => null;

	public TypeLoadException()
	{
	}

	public TypeLoadException(string message)
	{
	}

	protected TypeLoadException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

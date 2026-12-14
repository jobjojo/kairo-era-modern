using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ArgumentException : SystemException
{
	private const int Result = -2147024809;

	private string param_name;

	public virtual string ParamName => null;

	public override string Message => null;

	public ArgumentException()
	{
	}

	public ArgumentException(string message)
	{
	}

	public ArgumentException(string message, Exception innerException)
	{
	}

	public ArgumentException(string message, string paramName)
	{
	}

	public ArgumentException(string message, string paramName, Exception innerException)
	{
	}

	protected ArgumentException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

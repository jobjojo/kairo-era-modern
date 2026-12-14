using System.Runtime.Serialization;

namespace System;

[Serializable]
public class ObjectDisposedException : InvalidOperationException
{
	private string obj_name;

	private string msg;

	public override string Message => null;

	public ObjectDisposedException(string objectName)
	{
	}

	public ObjectDisposedException(string objectName, string message)
	{
	}

	protected ObjectDisposedException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

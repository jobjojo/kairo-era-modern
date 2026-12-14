using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class FileLoadException : IOException
{
	private const int Result = -2147024894;

	private string msg;

	private string fileName;

	private string fusionLog;

	public override string Message => null;

	public FileLoadException()
	{
	}

	protected FileLoadException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

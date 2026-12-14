using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public class FileNotFoundException : IOException
{
	private string fileName;

	private string fusionLog;

	public override string Message => null;

	public FileNotFoundException()
	{
	}

	public FileNotFoundException(string message)
	{
	}

	public FileNotFoundException(string message, string fileName)
	{
	}

	protected FileNotFoundException(SerializationInfo info, StreamingContext context)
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

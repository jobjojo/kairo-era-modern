using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class FileInfo : FileSystemInfo
{
	private bool exists;

	public override bool Exists => false;

	public override string Name => null;

	public long Length => 0L;

	public FileInfo(string fileName)
	{
	}

	private FileInfo(SerializationInfo info, StreamingContext context)
	{
	}

	internal override void InternalRefresh()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public sealed class DirectoryInfo : FileSystemInfo
{
	private string current;

	private string parent;

	public override bool Exists => false;

	public override string Name => null;

	public DirectoryInfo Parent => null;

	public DirectoryInfo(string path)
	{
	}

	internal DirectoryInfo(string path, bool simpleOriginalPath)
	{
	}

	private DirectoryInfo(SerializationInfo info, StreamingContext context)
	{
	}

	private void Initialize()
	{
	}

	public void Create()
	{
	}

	public override string ToString()
	{
		return null;
	}
}

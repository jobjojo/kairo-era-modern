using System.Runtime.Serialization;

namespace System.IO;

[Serializable]
public abstract class FileSystemInfo : MarshalByRefObject, ISerializable
{
	protected string FullPath;

	protected string OriginalPath;

	internal MonoIOStat stat;

	internal bool valid;

	public abstract bool Exists { get; }

	public abstract string Name { get; }

	public virtual string FullName => null;

	protected FileSystemInfo()
	{
	}

	protected FileSystemInfo(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal void Refresh(bool force)
	{
	}

	internal virtual void InternalRefresh()
	{
	}

	internal void CheckPath(string path)
	{
	}
}

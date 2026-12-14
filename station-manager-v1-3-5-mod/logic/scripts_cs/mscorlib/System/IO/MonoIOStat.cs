using System.Runtime.InteropServices;

namespace System.IO;

[StructLayout((LayoutKind)0, Size = 40)]
internal struct MonoIOStat
{
	public string Name;

	public FileAttributes Attributes;

	public long Length;

	public long CreationTime;

	public long LastAccessTime;

	public long LastWriteTime;
}

using System.Runtime.InteropServices;

namespace System.IO;

internal sealed class MonoIO
{
	public static readonly FileAttributes InvalidFileAttributes;

	public static readonly IntPtr InvalidHandle;

	public static IntPtr ConsoleOutput => (IntPtr)0;

	public static IntPtr ConsoleInput => (IntPtr)0;

	public static IntPtr ConsoleError => (IntPtr)0;

	public static char VolumeSeparatorChar => '\0';

	public static char DirectorySeparatorChar => '\0';

	public static char AltDirectorySeparatorChar => '\0';

	public static char PathSeparator => '\0';

	public static Exception GetException(MonoIOError error)
	{
		return null;
	}

	public static Exception GetException(string path, MonoIOError error)
	{
		return null;
	}

	public static bool CreateDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool RemoveDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static string[] GetFileSystemEntries(string path, string path_with_pattern, int attrs, int mask, out MonoIOError error)
	{
		error = default;
		return null;
	}

	public static string GetCurrentDirectory(out MonoIOError error)
	{
		error = default;
		return null;
	}

	public static bool CopyFile(string path, string dest, bool overwrite, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool DeleteFile(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static FileAttributes GetFileAttributes(string path, out MonoIOError error)
	{
		error = default;
		return (FileAttributes)0;
	}

	public static MonoFileType GetFileType(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return MonoFileType.Unknown;
	}

	public static bool Exists(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsFile(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsDirectory(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool ExistsSymlink(string path, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool GetFileStat(string path, out MonoIOStat stat, out MonoIOError error)
	{
		stat = default;
		error = default;
		return false;
	}

	public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error)
	{
		error = default;
		return (IntPtr)0;
	}

	public static bool Close(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return false;
	}

	public static int Read(IntPtr handle, byte[] dest, int dest_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	public static int Write(IntPtr handle, [In] byte[] src, int src_offset, int count, out MonoIOError error)
	{
		error = default;
		return 0;
	}

	public static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	public static long GetLength(IntPtr handle, out MonoIOError error)
	{
		error = default;
		return 0L;
	}

	public static bool SetLength(IntPtr handle, long length, out MonoIOError error)
	{
		error = default;
		return false;
	}
}

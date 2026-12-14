namespace System.IO;

public static class Path
{
	[Obsolete]
	public static readonly char[] InvalidPathChars;

	public static readonly char AltDirectorySeparatorChar;

	public static readonly char DirectorySeparatorChar;

	public static readonly char PathSeparator;

	internal static readonly string DirectorySeparatorStr;

	public static readonly char VolumeSeparatorChar;

	internal static readonly char[] PathSeparatorChars;

	private static readonly bool dirEqualsVolume;

	static Path()
	{
	}

	public static string ChangeExtension(string path, string extension)
	{
		return null;
	}

	public static string Combine(string path1, string path2)
	{
		return null;
	}

	internal static string CleanPath(string s)
	{
		return null;
	}

	public static string GetDirectoryName(string path)
	{
		return null;
	}

	public static string GetExtension(string path)
	{
		return null;
	}

	public static string GetFileName(string path)
	{
		return null;
	}

	public static string GetFileNameWithoutExtension(string path)
	{
		return null;
	}

	public static string GetFullPath(string path)
	{
		return null;
	}

	internal static string WindowsDriveAdjustment(string path)
	{
		return null;
	}

	internal static string InsecureGetFullPath(string path)
	{
		return null;
	}

	private static bool IsDsc(char c)
	{
		return false;
	}

	public static string GetPathRoot(string path)
	{
		return null;
	}

	public static bool IsPathRooted(string path)
	{
		return false;
	}

	public static char[] GetInvalidPathChars()
	{
		return null;
	}

	private static int findExtension(string path)
	{
		return 0;
	}

	private static string GetServerAndShare(string path)
	{
		return null;
	}

	private static bool SameRoot(string root, string path)
	{
		return false;
	}

	private static string CanonicalizePath(string path)
	{
		return null;
	}
}

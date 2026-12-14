using System.Collections;

namespace System.IO;

public static class Directory
{
	public static DirectoryInfo CreateDirectory(string path)
	{
		return null;
	}

	private static DirectoryInfo CreateDirectoriesInternal(string path)
	{
		return null;
	}

	public static void Delete(string path)
	{
	}

	private static void RecursiveDelete(string path)
	{
	}

	public static void Delete(string path, bool recursive)
	{
	}

	public static bool Exists(string path)
	{
		return false;
	}

	public static string GetCurrentDirectory()
	{
		return null;
	}

	public static string[] GetDirectories(string path)
	{
		return null;
	}

	public static string[] GetDirectories(string path, string searchPattern)
	{
		return null;
	}

	public static string[] GetFiles(string path)
	{
		return null;
	}

	public static string[] GetFiles(string path, string searchPattern)
	{
		return null;
	}

	public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		return null;
	}

	private static void GetFilesRecurse(string path, string searchPattern, ArrayList all)
	{
	}

	private static void CheckPathExceptions(string path)
	{
	}

	private static string[] GetFileSystemEntries(string path, string searchPattern, FileAttributes mask, FileAttributes attrs)
	{
		return null;
	}
}

using System.Text;

namespace System.IO;

public static class File
{
	public static void Copy(string sourceFileName, string destFileName)
	{
	}

	public static void Copy(string sourceFileName, string destFileName, bool overwrite)
	{
	}

	public static FileStream Create(string path)
	{
		return null;
	}

	public static FileStream Create(string path, int bufferSize)
	{
		return null;
	}

	public static void Delete(string path)
	{
	}

	public static bool Exists(string path)
	{
		return false;
	}

	public static FileAttributes GetAttributes(string path)
	{
		return (FileAttributes)0;
	}

	public static FileStream Open(string path, FileMode mode)
	{
		return null;
	}

	public static FileStream OpenRead(string path)
	{
		return null;
	}

	public static StreamReader OpenText(string path)
	{
		return null;
	}

	public static byte[] ReadAllBytes(string path)
	{
		return null;
	}

	public static string ReadAllText(string path)
	{
		return null;
	}

	public static string ReadAllText(string path, Encoding encoding)
	{
		return null;
	}

	public static void WriteAllBytes(string path, byte[] bytes)
	{
	}

	public static void WriteAllText(string path, string contents)
	{
	}

	public static void WriteAllText(string path, string contents, Encoding encoding)
	{
	}
}

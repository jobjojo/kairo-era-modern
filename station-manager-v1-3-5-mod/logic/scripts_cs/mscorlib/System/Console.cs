using System.IO;
using System.Text;

namespace System;

public static class Console
{
	internal static TextWriter stdout;

	private static TextWriter stderr;

	private static TextReader stdin;

	private static Encoding inputEncoding;

	private static Encoding outputEncoding;

	public static TextWriter Error => null;

	public static TextWriter Out => null;

	static Console()
	{
	}

	private static void SetEncodings(Encoding inputEncoding, Encoding outputEncoding)
	{
	}

	private static Stream Open(IntPtr handle, FileAccess access, int bufferSize)
	{
		return null;
	}

	public static Stream OpenStandardError(int bufferSize)
	{
		return null;
	}

	public static Stream OpenStandardInput(int bufferSize)
	{
		return null;
	}

	public static Stream OpenStandardOutput(int bufferSize)
	{
		return null;
	}
}

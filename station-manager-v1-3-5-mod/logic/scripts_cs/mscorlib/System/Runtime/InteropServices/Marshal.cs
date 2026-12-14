using System.Security;

namespace System.Runtime.InteropServices;

[SuppressUnmanagedCodeSecurity]
public static class Marshal
{
	public static readonly int SystemMaxDBCSCharSize;

	public static readonly int SystemDefaultCharSize;

	static Marshal()
	{
	}

	public static IntPtr AllocCoTaskMem(int cb)
	{
		return (IntPtr)0;
	}

	private static void copy_from_unmanaged(IntPtr source, int startIndex, Array destination, int length)
	{
	}

	public static void Copy(IntPtr source, byte[] destination, int startIndex, int length)
	{
	}

	public static void Copy(IntPtr source, char[] destination, int startIndex, int length)
	{
	}

	public static void FreeBSTR(IntPtr ptr)
	{
	}

	public static int GetLastWin32Error()
	{
		return 0;
	}

	public static object PtrToStructure(IntPtr ptr, Type structureType)
	{
		return null;
	}

	public static byte ReadByte(IntPtr ptr, int ofs)
	{
		return 0;
	}

	public static IntPtr SecureStringToBSTR(SecureString s)
	{
		return (IntPtr)0;
	}

	public static void WriteByte(IntPtr ptr, int ofs, byte val)
	{
	}

	public static void WriteInt16(IntPtr ptr, int ofs, short val)
	{
	}

	public static void WriteInt32(IntPtr ptr, int ofs, int val)
	{
	}
}

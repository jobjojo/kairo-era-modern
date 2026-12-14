namespace System;

public static class BitConverter
{
	private static readonly bool SwappedWordsInDouble;

	public static readonly bool IsLittleEndian;

	private static bool AmILittleEndian()
	{
		return false;
	}

	private static bool DoubleWordsAreSwapped()
	{
		return false;
	}

	public static long DoubleToInt64Bits(double value)
	{
		return 0L;
	}

	private unsafe static byte[] GetBytes(byte* ptr, int count)
	{
		return null;
	}

	public static byte[] GetBytes(short value)
	{
		return null;
	}

	public static byte[] GetBytes(int value)
	{
		return null;
	}

	public static byte[] GetBytes(long value)
	{
		return null;
	}

	public static byte[] GetBytes(ushort value)
	{
		return null;
	}

	public static byte[] GetBytes(uint value)
	{
		return null;
	}

	public static byte[] GetBytes(ulong value)
	{
		return null;
	}

	public static byte[] GetBytes(float value)
	{
		return null;
	}

	public static byte[] GetBytes(double value)
	{
		return null;
	}

	private unsafe static void PutBytes(byte* dst, byte[] src, int start_index, int count)
	{
	}

	public static short ToInt16(byte[] value, int startIndex)
	{
		return 0;
	}

	public static int ToInt32(byte[] value, int startIndex)
	{
		return 0;
	}

	public static long ToInt64(byte[] value, int startIndex)
	{
		return 0L;
	}

	public static ushort ToUInt16(byte[] value, int startIndex)
	{
		return 0;
	}

	public static uint ToUInt32(byte[] value, int startIndex)
	{
		return 0u;
	}

	public static ulong ToUInt64(byte[] value, int startIndex)
	{
		return 0uL;
	}

	public static float ToSingle(byte[] value, int startIndex)
	{
		return 0f;
	}

	public static double ToDouble(byte[] value, int startIndex)
	{
		return 0.0;
	}

	public static string ToString(byte[] value)
	{
		return null;
	}

	public static string ToString(byte[] value, int startIndex, int length)
	{
		return null;
	}
}

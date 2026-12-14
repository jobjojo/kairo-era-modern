namespace System.Runtime.Serialization.Formatters.Binary;

internal class BinaryCommon
{
	public static byte[] BinaryHeader;

	private static Type[] _typeCodesToType;

	private static byte[] _typeCodeMap;

	public static bool UseReflectionSerialization;

	static BinaryCommon()
	{
	}

	public static bool IsPrimitive(Type type)
	{
		return false;
	}

	public static Type GetTypeFromCode(int code)
	{
		return null;
	}

	public static void SwapBytes(byte[] byteArray, int size, int dataSize)
	{
	}
}

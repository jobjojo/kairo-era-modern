namespace System.Runtime.CompilerServices;

public static class RuntimeHelpers
{
	public static int OffsetToStringData => 0;

	private static void InitializeArray(Array array, IntPtr fldHandle)
	{
	}

	public static void InitializeArray(Array array, RuntimeFieldHandle fldHandle)
	{
	}
}

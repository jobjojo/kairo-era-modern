namespace System;

public static class GC
{
	public static int MaxGeneration => 0;

	private static void InternalCollect(int generation)
	{
	}

	public static void Collect()
	{
	}

	public static void Collect(int generation)
	{
	}

	public static void SuppressFinalize(object obj)
	{
	}

	public static void WaitForPendingFinalizers()
	{
	}
}

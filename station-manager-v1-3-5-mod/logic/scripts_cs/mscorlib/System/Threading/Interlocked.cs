namespace System.Threading;

public static class Interlocked
{
	public static int CompareExchange(ref int location1, int value, int comparand)
	{
		return 0;
	}

	public static float CompareExchange(ref float location1, float value, float comparand)
	{
		return 0f;
	}

	public static T CompareExchange<T>(ref T location1, T value, T comparand) where T : class
	{
		return null;
	}
}

namespace System.Threading;

public static class Monitor
{
	public static void Enter(object obj)
	{
	}

	public static void Exit(object obj)
	{
	}

	private static void Monitor_pulse(object obj)
	{
	}

	private static bool Monitor_test_synchronised(object obj)
	{
		return false;
	}

	public static void Pulse(object obj)
	{
	}

	private static bool Monitor_wait(object obj, int ms)
	{
		return false;
	}

	public static bool Wait(object obj, int millisecondsTimeout)
	{
		return false;
	}
}

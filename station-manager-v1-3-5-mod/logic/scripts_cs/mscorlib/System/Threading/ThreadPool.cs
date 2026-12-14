namespace System.Threading;

public static class ThreadPool
{
	public static void GetMaxThreads(out int workerThreads, out int completionPortThreads)
	{
		workerThreads = default;
		completionPortThreads = default;
	}

	[MonoTODO]
	public static bool SetMaxThreads(int workerThreads, int completionPortThreads)
	{
		return false;
	}

	public static bool QueueUserWorkItem(WaitCallback callBack, object state)
	{
		return false;
	}
}

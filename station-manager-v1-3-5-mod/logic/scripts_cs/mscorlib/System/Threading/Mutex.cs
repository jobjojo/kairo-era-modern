namespace System.Threading;

public sealed class Mutex : WaitHandle
{
	public Mutex(bool initiallyOwned)
	{
	}

	private static IntPtr CreateMutex_internal(bool initiallyOwned, string name, out bool created)
	{
		created = default;
		return (IntPtr)0;
	}

	private static bool ReleaseMutex_internal(IntPtr handle)
	{
		return false;
	}

	public void ReleaseMutex()
	{
	}
}

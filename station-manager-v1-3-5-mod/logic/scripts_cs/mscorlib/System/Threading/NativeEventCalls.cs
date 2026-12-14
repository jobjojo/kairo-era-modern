namespace System.Threading;

internal sealed class NativeEventCalls
{
	public static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out bool created)
	{
		created = default;
		return (IntPtr)0;
	}

	public static bool SetEvent_internal(IntPtr handle)
	{
		return false;
	}

	public static bool ResetEvent_internal(IntPtr handle)
	{
		return false;
	}

	public static void CloseEvent_internal(IntPtr handle)
	{
	}
}

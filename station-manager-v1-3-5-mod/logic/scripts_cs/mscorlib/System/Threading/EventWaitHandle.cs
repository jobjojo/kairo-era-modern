namespace System.Threading;

public class EventWaitHandle : WaitHandle
{
	public EventWaitHandle(bool initialState, EventResetMode mode)
	{
	}

	private bool IsManualReset(EventResetMode mode)
	{
		return false;
	}

	public bool Reset()
	{
		return false;
	}

	public bool Set()
	{
		return false;
	}
}

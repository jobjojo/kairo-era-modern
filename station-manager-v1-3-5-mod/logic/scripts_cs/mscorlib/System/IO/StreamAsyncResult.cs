using System.Threading;

namespace System.IO;

internal class StreamAsyncResult : IAsyncResult
{
	private object state;

	private bool completed;

	private bool done;

	private Exception exc;

	private int nbytes;

	private ManualResetEvent wh;

	public object AsyncState => null;

	public WaitHandle AsyncWaitHandle => null;

	public bool IsCompleted => false;

	public Exception Exception => null;

	public int NBytes => 0;

	public bool Done
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public StreamAsyncResult(object state)
	{
	}

	public void SetComplete(Exception e)
	{
	}

	public void SetComplete(Exception e, int nbytes)
	{
	}
}

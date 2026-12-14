using Microsoft.Win32.SafeHandles;

namespace System.Threading;

public abstract class WaitHandle : MarshalByRefObject, IDisposable
{
	public const int WaitTimeout = 258;

	private SafeWaitHandle safe_wait_handle;

	protected static readonly IntPtr InvalidHandle;

	private bool disposed;

	[Obsolete]
	public virtual IntPtr Handle
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	void IDisposable.Dispose()
	{
	}

	private bool WaitOne_internal(IntPtr handle, int ms, bool exitContext)
	{
		return false;
	}

	protected virtual void Dispose(bool explicitDisposing)
	{
	}

	public virtual bool WaitOne()
	{
		return false;
	}

	public virtual bool WaitOne(int millisecondsTimeout, bool exitContext)
	{
		return false;
	}

	internal void CheckDisposed()
	{
	}

	~WaitHandle()
	{
	}
}

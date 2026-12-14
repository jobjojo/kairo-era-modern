using System.Runtime.ConstrainedExecution;

namespace System.Runtime.InteropServices;

public abstract class SafeHandle : CriticalFinalizerObject, IDisposable
{
	protected IntPtr handle;

	private IntPtr invalid_handle_value;

	private int refcount;

	private bool owns_handle;

	public abstract bool IsInvalid { get; }

	protected SafeHandle(IntPtr invalidHandleValue, bool ownsHandle)
	{
	}

	public void Close()
	{
	}

	public void DangerousAddRef(ref bool success)
	{
	}

	public IntPtr DangerousGetHandle()
	{
		return (IntPtr)0;
	}

	public void DangerousRelease()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	protected abstract bool ReleaseHandle();

	protected void SetHandle(IntPtr handle)
	{
	}

	~SafeHandle()
	{
	}
}

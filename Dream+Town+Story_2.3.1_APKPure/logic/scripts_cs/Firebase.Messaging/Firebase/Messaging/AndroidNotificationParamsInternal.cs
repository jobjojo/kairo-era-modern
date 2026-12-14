using System;
using System.Runtime.InteropServices;

namespace Firebase.Messaging;

internal class AndroidNotificationParamsInternal : IDisposable
{
	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public string channel_id => null;

	internal AndroidNotificationParamsInternal(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~AndroidNotificationParamsInternal()
	{
	}

	public void Dispose()
	{
	}

	public virtual void Dispose(bool disposing)
	{
	}
}

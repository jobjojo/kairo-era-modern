using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Firebase.Messaging;

internal class FirebaseMessageInternal : IDisposable
{
	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public string from => null;

	public string to => null;

	public string collapse_key => null;

	public IDictionary<string, string> data => null;

	public CharVector raw_data => null;

	public string message_id => null;

	public string message_type => null;

	public string priority => null;

	public int time_to_live => 0;

	public string error => null;

	public string error_description => null;

	internal FirebaseNotificationInternal notification => null;

	public bool notification_opened => false;

	public string link => null;

	internal FirebaseMessageInternal(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~FirebaseMessageInternal()
	{
	}

	public void Dispose()
	{
	}

	public virtual void Dispose(bool disposing)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Firebase.Messaging;

internal class FirebaseNotificationInternal : IDisposable
{
	private HandleRef swigCPtr;

	protected bool swigCMemOwn;

	public string title => null;

	public string body => null;

	public string icon => null;

	public string sound => null;

	public string badge => null;

	public string tag => null;

	public string color => null;

	public string click_action => null;

	public string body_loc_key => null;

	public IEnumerable<string> body_loc_args => null;

	public string title_loc_key => null;

	public IEnumerable<string> title_loc_args => null;

	internal AndroidNotificationParamsInternal android => null;

	internal FirebaseNotificationInternal(IntPtr cPtr, bool cMemoryOwn)
	{
	}

	~FirebaseNotificationInternal()
	{
	}

	public void Dispose()
	{
	}

	public virtual void Dispose(bool disposing)
	{
	}
}

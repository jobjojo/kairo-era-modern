using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System;

[Serializable]
public class WeakReference : ISerializable
{
	private bool isLongReference;

	private GCHandle gcHandle;

	public virtual object Target => null;

	public virtual bool TrackResurrection => false;

	protected WeakReference()
	{
	}

	public WeakReference(object target)
	{
	}

	public WeakReference(object target, bool trackResurrection)
	{
	}

	protected WeakReference(SerializationInfo info, StreamingContext context)
	{
	}

	private void AllocateHandle(object target)
	{
	}

	~WeakReference()
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}
}

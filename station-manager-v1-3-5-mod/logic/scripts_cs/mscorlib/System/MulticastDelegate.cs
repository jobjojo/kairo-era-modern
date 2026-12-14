using System.Runtime.Serialization;

namespace System;

[Serializable]
public abstract class MulticastDelegate : Delegate
{
	private MulticastDelegate prev;

	private MulticastDelegate kpm_next;

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public sealed override bool Equals(object obj)
	{
		return false;
	}

	public sealed override int GetHashCode()
	{
		return 0;
	}

	public sealed override Delegate[] GetInvocationList()
	{
		return null;
	}

	protected sealed override Delegate CombineImpl(Delegate follow)
	{
		return null;
	}

	private bool BaseEquals(MulticastDelegate value)
	{
		return false;
	}

	private static MulticastDelegate KPM(MulticastDelegate needle, MulticastDelegate haystack, out MulticastDelegate tail)
	{
		tail = null;
		return null;
	}

	protected sealed override Delegate RemoveImpl(Delegate value)
	{
		return null;
	}
}

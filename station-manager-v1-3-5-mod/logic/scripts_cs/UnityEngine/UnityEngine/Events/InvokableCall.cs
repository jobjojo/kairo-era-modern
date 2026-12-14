using System.Reflection;
using System.Runtime.CompilerServices;

namespace UnityEngine.Events;

internal class InvokableCall : BaseInvokableCall
{
	private UnityAction Delegate__BackingField;

	private event UnityAction Delegate
	{
		add
		{
		}
		remove
		{
		}
	}

	public InvokableCall(object target, MethodInfo theFunction)
	{
	}

	public InvokableCall(UnityAction action)
	{
	}

	public override void Invoke(object[] args)
	{
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		return false;
	}
}
internal class InvokableCall<T1> : BaseInvokableCall
{
	private UnityAction<T1> Delegate__BackingField;

	protected event UnityAction<T1> Delegate
	{
		add
		{
		}
		remove
		{
		}
	}

	public InvokableCall(object target, MethodInfo theFunction)
	{
	}

	public InvokableCall(UnityAction<T1> action)
	{
	}

	public override void Invoke(object[] args)
	{
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		return false;
	}
}
internal class InvokableCall<T1, T2> : BaseInvokableCall
{
	[CompilerGenerated]
	private UnityAction<T1, T2> Delegate;

	public InvokableCall(object target, MethodInfo theFunction)
	{
	}

	public override void Invoke(object[] args)
	{
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		return false;
	}
}
internal class InvokableCall<T1, T2, T3> : BaseInvokableCall
{
	[CompilerGenerated]
	private UnityAction<T1, T2, T3> Delegate;

	public InvokableCall(object target, MethodInfo theFunction)
	{
	}

	public override void Invoke(object[] args)
	{
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		return false;
	}
}
internal class InvokableCall<T1, T2, T3, T4> : BaseInvokableCall
{
	[CompilerGenerated]
	private UnityAction<T1, T2, T3, T4> Delegate;

	public InvokableCall(object target, MethodInfo theFunction)
	{
	}

	public override void Invoke(object[] args)
	{
	}

	public override bool Find(object targetObj, MethodInfo method)
	{
		return false;
	}
}

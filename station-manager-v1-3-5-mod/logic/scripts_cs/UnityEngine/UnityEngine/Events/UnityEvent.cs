using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events;

[Serializable]
public class UnityEvent : UnityEventBase
{
	private readonly object[] m_InvokeArray;

	[RequiredByNativeCode]
	public UnityEvent()
	{
	}

	public void AddListener(UnityAction call)
	{
	}

	protected override MethodInfo FindMethod_Impl(string name, object targetObj)
	{
		return null;
	}

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
	{
		return null;
	}

	private static BaseInvokableCall GetDelegate(UnityAction action)
	{
		return null;
	}

	public void Invoke()
	{
	}
}
[Serializable]
public abstract class UnityEvent<T0> : UnityEventBase
{
	private readonly object[] m_InvokeArray;

	[RequiredByNativeCode]
	public UnityEvent()
	{
	}

	public void AddListener(UnityAction<T0> call)
	{
	}

	public void RemoveListener(UnityAction<T0> call)
	{
	}

	protected override MethodInfo FindMethod_Impl(string name, object targetObj)
	{
		return null;
	}

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
	{
		return null;
	}

	private static BaseInvokableCall GetDelegate(UnityAction<T0> action)
	{
		return null;
	}

	public void Invoke(T0 arg0)
	{
	}
}
[Serializable]
public abstract class UnityEvent<T0, T1> : UnityEventBase
{
	private readonly object[] m_InvokeArray;

	[RequiredByNativeCode]
	public UnityEvent()
	{
	}

	protected override MethodInfo FindMethod_Impl(string name, object targetObj)
	{
		return null;
	}

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
	{
		return null;
	}

	public void Invoke(T0 arg0, T1 arg1)
	{
	}
}
[Serializable]
public abstract class UnityEvent<T0, T1, T2> : UnityEventBase
{
	private readonly object[] m_InvokeArray;

	[RequiredByNativeCode]
	public UnityEvent()
	{
	}

	protected override MethodInfo FindMethod_Impl(string name, object targetObj)
	{
		return null;
	}

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
	{
		return null;
	}
}
[Serializable]
public abstract class UnityEvent<T0, T1, T2, T3> : UnityEventBase
{
	private readonly object[] m_InvokeArray;

	[RequiredByNativeCode]
	public UnityEvent()
	{
	}

	protected override MethodInfo FindMethod_Impl(string name, object targetObj)
	{
		return null;
	}

	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction)
	{
		return null;
	}
}

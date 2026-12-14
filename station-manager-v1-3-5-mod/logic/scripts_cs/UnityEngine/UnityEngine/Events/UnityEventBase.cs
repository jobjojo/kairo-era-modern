using System;
using System.Reflection;
using UnityEngine.Scripting;

namespace UnityEngine.Events;

[Serializable]
[UsedByNativeCode]
public abstract class UnityEventBase : ISerializationCallbackReceiver
{
	private InvokableCallList m_Calls;

	[SerializeField]
	private PersistentCallGroup m_PersistentCalls;

	[SerializeField]
	private string m_TypeName;

	private bool m_CallsDirty;

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	protected abstract MethodInfo FindMethod_Impl(string name, object targetObj);

	internal abstract BaseInvokableCall GetDelegate(object target, MethodInfo theFunction);

	internal MethodInfo FindMethod(PersistentCall call)
	{
		return null;
	}

	internal MethodInfo FindMethod(string name, object listener, PersistentListenerMode mode, Type argumentType)
	{
		return null;
	}

	private void DirtyPersistentCalls()
	{
	}

	private void RebuildPersistentCallsIfNeeded()
	{
	}

	internal void AddCall(BaseInvokableCall call)
	{
	}

	protected void RemoveListener(object targetObj, MethodInfo method)
	{
	}

	public void RemoveAllListeners()
	{
	}

	protected void Invoke(object[] parameters)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public static MethodInfo GetValidMethodInfo(object obj, string functionName, Type[] argumentTypes)
	{
		return null;
	}
}

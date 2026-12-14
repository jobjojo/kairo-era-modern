using System;
using System.Reflection;

namespace UnityEngine.Events;

[Serializable]
internal class PersistentCall
{
	[SerializeField]
	private Object m_Target;

	[SerializeField]
	private string m_MethodName;

	[SerializeField]
	private PersistentListenerMode m_Mode;

	[SerializeField]
	private ArgumentCache m_Arguments;

	[SerializeField]
	private UnityEventCallState m_CallState;

	public Object target => null;

	public string methodName => null;

	public PersistentListenerMode mode => PersistentListenerMode.EventDefined;

	public ArgumentCache arguments => null;

	public bool IsValid()
	{
		return false;
	}

	public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent)
	{
		return null;
	}

	private static BaseInvokableCall GetObjectCall(Object target, MethodInfo method, ArgumentCache arguments)
	{
		return null;
	}
}

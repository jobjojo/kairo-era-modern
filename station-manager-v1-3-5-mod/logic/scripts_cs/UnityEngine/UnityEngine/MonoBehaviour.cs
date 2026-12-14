using System;
using System.Collections;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
public class MonoBehaviour : Behaviour
{
	public bool useGUILayout
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private void Internal_CancelInvokeAll()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private bool Internal_IsInvokingAll()
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public void Invoke(string methodName, float time)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void InvokeRepeating(string methodName, float time, float repeatRate)
	{
	}

	public void CancelInvoke()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void CancelInvoke(string methodName)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public bool IsInvoking(string methodName)
	{
		return false;
	}

	public bool IsInvoking()
	{
		return false;
	}

	public Coroutine StartCoroutine(IEnumerator routine)
	{
		return null;
	}

	[Obsolete]
	public Coroutine StartCoroutine_Auto(IEnumerator routine)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private Coroutine StartCoroutine_Auto_Internal(IEnumerator routine)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public Coroutine StartCoroutine(string methodName, object value)
	{
		return null;
	}

	[ExcludeFromDocs]
	public Coroutine StartCoroutine(string methodName)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public void StopCoroutine(string methodName)
	{
	}

	public void StopCoroutine(IEnumerator routine)
	{
	}

	public void StopCoroutine(Coroutine routine)
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void StopCoroutineViaEnumerator_Auto(IEnumerator routine)
	{
	}

	[GeneratedByOldBindingsGenerator]
	internal void StopCoroutine_Auto(Coroutine routine)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void StopAllCoroutines()
	{
	}

	public static void print(object message)
	{
	}
}

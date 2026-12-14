using System;
using System.Collections.Generic;
using System.Security;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
public class Component : Object
{
	public Transform transform
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public GameObject gameObject
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public string tag
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Component GetComponent(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	internal void GetComponentFastPath(Type type, IntPtr oneFurtherThanResultValue)
	{
	}

	[SecuritySafeCritical]
	public T GetComponent<T>()
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	public Component GetComponent(string type)
	{
		return null;
	}

	public Component GetComponentInChildren(Type t, bool includeInactive)
	{
		return null;
	}

	public Component GetComponentInChildren(Type t)
	{
		return null;
	}

	[ExcludeFromDocs]
	public T GetComponentInChildren<T>()
	{
		return default;
	}

	public T GetComponentInChildren<T>(bool includeInactive)
	{
		return default;
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInChildren(Type t)
	{
		return null;
	}

	public Component[] GetComponentsInChildren(Type t, bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInChildren<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInChildren<T>(bool includeInactive, List<T> result)
	{
	}

	public T[] GetComponentsInChildren<T>()
	{
		return null;
	}

	public void GetComponentsInChildren<T>(List<T> results)
	{
	}

	public Component GetComponentInParent(Type t)
	{
		return null;
	}

	public T GetComponentInParent<T>()
	{
		return default;
	}

	[ExcludeFromDocs]
	public Component[] GetComponentsInParent(Type t)
	{
		return null;
	}

	public Component[] GetComponentsInParent(Type t, bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInParent<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInParent<T>()
	{
		return null;
	}

	public Component[] GetComponents(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private void GetComponentsForListInternal(Type searchType, object resultList)
	{
	}

	public void GetComponents(Type type, List<Component> results)
	{
	}

	public void GetComponents<T>(List<T> results)
	{
	}

	public T[] GetComponents<T>()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public bool CompareTag(string tag)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public void SendMessageUpwards(string methodName, object value, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessageUpwards(string methodName)
	{
	}

	public void SendMessageUpwards(string methodName, SendMessageOptions options)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SendMessage(string methodName, object value, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName, object value)
	{
	}

	[ExcludeFromDocs]
	public void SendMessage(string methodName)
	{
	}

	public void SendMessage(string methodName, SendMessageOptions options)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void BroadcastMessage(string methodName, object parameter, SendMessageOptions options)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName, object parameter)
	{
	}

	[ExcludeFromDocs]
	public void BroadcastMessage(string methodName)
	{
	}

	public void BroadcastMessage(string methodName, SendMessageOptions options)
	{
	}
}

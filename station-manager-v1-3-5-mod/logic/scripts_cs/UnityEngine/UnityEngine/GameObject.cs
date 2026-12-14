using System;
using System.Collections.Generic;
using System.Security;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class GameObject : Object
{
	public Transform transform
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public int layer
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool activeSelf
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool activeInHierarchy
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public string tag
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public GameObject gameObject => null;

	public GameObject(string name)
	{
	}

	public GameObject()
	{
	}

	public GameObject(string name, params Type[] components)
	{
	}

	[GeneratedByOldBindingsGenerator]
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
	public Component GetComponentInChildren(Type type, bool includeInactive)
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

	[GeneratedByOldBindingsGenerator]
	public Component GetComponentInParent(Type type)
	{
		return null;
	}

	public Component[] GetComponents(Type type)
	{
		return null;
	}

	public T[] GetComponents<T>()
	{
		return null;
	}

	public void GetComponents<T>(List<T> results)
	{
	}

	public Component[] GetComponentsInChildren(Type type, bool includeInactive)
	{
		return null;
	}

	public T[] GetComponentsInChildren<T>(bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInChildren<T>(bool includeInactive, List<T> results)
	{
	}

	public Component[] GetComponentsInParent(Type type, bool includeInactive)
	{
		return null;
	}

	public void GetComponentsInParent<T>(bool includeInactive, List<T> results)
	{
	}

	public T[] GetComponentsInParent<T>(bool includeInactive)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private Array GetComponentsInternal(Type type, bool useSearchTypeAsArrayReturnType, bool recursive, bool includeInactive, bool reverse, object resultList)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public void SetActive(bool value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void SendMessage(string methodName, object value, SendMessageOptions options)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private Component Internal_AddComponentWithType(Type componentType)
	{
		return null;
	}

	public Component AddComponent(Type componentType)
	{
		return null;
	}

	public T AddComponent<T>() where T : Component
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_CreateGameObject([Writable] GameObject mono, string name)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static GameObject Find(string name)
	{
		return null;
	}
}

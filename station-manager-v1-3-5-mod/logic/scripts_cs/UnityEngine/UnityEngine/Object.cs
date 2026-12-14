using System;
using System.Runtime.InteropServices;
using System.Security;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class Object
{
	private IntPtr m_CachedPtr;

	internal static int OffsetOfInstanceIDInCPlusPlusObject;

	public string name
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

	public HideFlags hideFlags
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return HideFlags.None;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	private static Object Internal_CloneSingle(Object data)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static Object Internal_CloneSingleWithParent(Object data, Transform parent, bool worldPositionStays)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	private static Object Internal_InstantiateSingle(Object data, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static Object INTERNAL_CALL_Internal_InstantiateSingle(Object data, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}

	private static Object Internal_InstantiateSingleWithParent(Object data, Transform parent, Vector3 pos, Quaternion rot)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static Object INTERNAL_CALL_Internal_InstantiateSingleWithParent(Object data, Transform parent, ref Vector3 pos, ref Quaternion rot)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private static int GetOffsetOfInstanceIDInCPlusPlusObject()
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void EnsureRunningOnMainThread()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void Destroy(Object obj, float t)
	{
	}

	[ExcludeFromDocs]
	public static void Destroy(Object obj)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void DestroyImmediate(Object obj, bool allowDestroyingAssets)
	{
	}

	[ExcludeFromDocs]
	public static void DestroyImmediate(Object obj)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static Object[] FindObjectsOfType(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static void DontDestroyOnLoad(Object target)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void DestroyObject(Object obj, float t)
	{
	}

	[ExcludeFromDocs]
	public static void DestroyObject(Object obj)
	{
	}

	[Obsolete]
	[GeneratedByOldBindingsGenerator]
	public static Object[] FindSceneObjectsOfType(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[Obsolete]
	public static Object[] FindObjectsOfTypeIncludingAssets(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public override string ToString()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	internal static bool DoesObjectWithInstanceIDExist(int instanceID)
	{
		return false;
	}

	[SecuritySafeCritical]
	public int GetInstanceID()
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public static implicit operator bool(Object exists)
	{
		return false;
	}

	private static bool CompareBaseObjects(Object lhs, Object rhs)
	{
		return false;
	}

	private static bool IsNativeObjectAlive(Object o)
	{
		return false;
	}

	private IntPtr GetCachedPtr()
	{
		return (IntPtr)0;
	}

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation)
	{
		return null;
	}

	public static Object Instantiate(Object original, Vector3 position, Quaternion rotation, Transform parent)
	{
		return null;
	}

	public static Object Instantiate(Object original)
	{
		return null;
	}

	public static Object Instantiate(Object original, Transform parent)
	{
		return null;
	}

	public static Object Instantiate(Object original, Transform parent, bool instantiateInWorldSpace)
	{
		return null;
	}

	public static T Instantiate<T>(T original) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent) where T : Object
	{
		return null;
	}

	public static T Instantiate<T>(T original, Transform parent, bool worldPositionStays) where T : Object
	{
		return null;
	}

	public static T[] FindObjectsOfType<T>() where T : Object
	{
		return null;
	}

	public static T FindObjectOfType<T>() where T : Object
	{
		return null;
	}

	private static void CheckNullArgument(object arg, string message)
	{
	}

	public static Object FindObjectOfType(Type type)
	{
		return null;
	}

	public static bool operator ==(Object x, Object y)
	{
		return false;
	}

	public static bool operator !=(Object x, Object y)
	{
		return false;
	}
}

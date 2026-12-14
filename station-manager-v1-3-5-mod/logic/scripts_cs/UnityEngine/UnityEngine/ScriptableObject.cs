using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[RequiredByNativeCode]
public class ScriptableObject : Object
{
	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	private static void Internal_CreateScriptableObject([Writable] ScriptableObject self)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static ScriptableObject CreateInstance(string className)
	{
		return null;
	}

	public static ScriptableObject CreateInstance(Type type)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static ScriptableObject CreateInstanceFromType(Type type)
	{
		return null;
	}

	public static T CreateInstance<T>() where T : ScriptableObject
	{
		return null;
	}
}

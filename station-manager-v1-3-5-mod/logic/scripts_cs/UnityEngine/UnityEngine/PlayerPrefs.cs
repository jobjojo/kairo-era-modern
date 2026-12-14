using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class PlayerPrefs
{
	[GeneratedByOldBindingsGenerator]
	private static bool TrySetInt(string key, int value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool TrySetFloat(string key, float value)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool TrySetSetString(string key, string value)
	{
		return false;
	}

	public static void SetInt(string key, int value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static int GetInt(string key, int defaultValue)
	{
		return 0;
	}

	[ExcludeFromDocs]
	public static int GetInt(string key)
	{
		return 0;
	}

	public static void SetFloat(string key, float value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static float GetFloat(string key, float defaultValue)
	{
		return 0f;
	}

	[ExcludeFromDocs]
	public static float GetFloat(string key)
	{
		return 0f;
	}

	public static void SetString(string key, string value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static string GetString(string key, string defaultValue)
	{
		return null;
	}

	[ExcludeFromDocs]
	public static string GetString(string key)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool HasKey(string key)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static void DeleteKey(string key)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void DeleteAll()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void Save()
	{
	}
}

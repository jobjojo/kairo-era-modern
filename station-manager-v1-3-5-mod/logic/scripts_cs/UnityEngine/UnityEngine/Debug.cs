using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Debug
{
	internal static ILogger s_Logger;

	public static ILogger logger => null;

	public static bool isDebugBuild
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static void Log(object message)
	{
	}

	public static void LogFormat(string format, params object[] args)
	{
	}

	public static void LogError(object message)
	{
	}

	public static void LogError(object message, Object context)
	{
	}

	public static void LogErrorFormat(Object context, string format, params object[] args)
	{
	}

	public static void LogException(Exception exception)
	{
	}

	public static void LogException(Exception exception, Object context)
	{
	}

	public static void LogWarning(object message)
	{
	}

	public static void LogWarning(object message, Object context)
	{
	}

	public static void LogWarningFormat(string format, params object[] args)
	{
	}

	public static void LogWarningFormat(Object context, string format, params object[] args)
	{
	}
}

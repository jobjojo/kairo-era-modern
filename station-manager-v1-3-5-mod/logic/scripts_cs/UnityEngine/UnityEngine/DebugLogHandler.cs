using System;
using UnityEngine.Scripting;

namespace UnityEngine;

internal sealed class DebugLogHandler : ILogHandler
{
	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	internal static void Internal_Log(LogType level, string msg, [Writable] Object obj)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	internal static void Internal_LogException(Exception exception, [Writable] Object obj)
	{
	}

	public void LogFormat(LogType logType, Object context, string format, params object[] args)
	{
	}

	public void LogException(Exception exception, Object context)
	{
	}
}

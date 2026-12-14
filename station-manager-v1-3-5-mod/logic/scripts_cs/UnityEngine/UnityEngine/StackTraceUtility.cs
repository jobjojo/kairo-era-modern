using System.Diagnostics;
using System.Security;
using UnityEngine.Scripting;

namespace UnityEngine;

public class StackTraceUtility
{
	private static string projectFolder;

	[RequiredByNativeCode]
	internal static void SetProjectFolder(string folder)
	{
	}

	[RequiredByNativeCode]
	[SecuritySafeCritical]
	public static string ExtractStackTrace()
	{
		return null;
	}

	private static bool IsSystemStacktraceType(object name)
	{
		return false;
	}

	[SecuritySafeCritical]
	[RequiredByNativeCode]
	internal static void ExtractStringFromExceptionInternal(object exceptiono, out string message, out string stackTrace)
	{
		message = null;
		stackTrace = null;
	}

	[RequiredByNativeCode]
	internal static string PostprocessStacktrace(string oldString, bool stripEngineInternalInformation)
	{
		return null;
	}

	[SecuritySafeCritical]
	internal static string ExtractFormattedStackTrace(StackTrace stackTrace)
	{
		return null;
	}
}

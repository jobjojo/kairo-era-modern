using System;
using System.Collections;
using System.Security;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
internal class SetupCoroutine
{
	[SecuritySafeCritical]
	[RequiredByNativeCode]
	public static void InvokeMoveNext(IEnumerator enumerator, IntPtr returnValueAddress)
	{
	}

	[RequiredByNativeCode]
	public static object InvokeMember(object behaviour, string name, object variable)
	{
		return null;
	}
}

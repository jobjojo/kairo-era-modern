using System;
using System.Collections;
using System.Diagnostics;

namespace UnityEngine.Purchasing;

internal class AsyncUtil : MonoBehaviour, IAsyncUtil
{
	public void Get(string url, Action<string> responseHandler, Action<string> errorHandler)
	{
	}

	public void Schedule(Action a, int delayInSeconds)
	{
	}

	[DebuggerHidden]
	private IEnumerator DoInvoke(Action a, int delayInSeconds)
	{
		return null;
	}

	[DebuggerHidden]
	private IEnumerator Process(WWW request, Action<string> responseHandler, Action<string> errorHandler)
	{
		return null;
	}
}

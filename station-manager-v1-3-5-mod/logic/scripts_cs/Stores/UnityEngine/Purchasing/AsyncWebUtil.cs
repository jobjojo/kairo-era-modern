using System;
using System.Collections;

namespace UnityEngine.Purchasing;

internal class AsyncWebUtil : MonoBehaviour, IAsyncWebUtil
{
	public void Get(string url, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds = 5)
	{
	}

	public void Post(string url, string body, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds = 5)
	{
	}

	public void Schedule(Action a, int delayInSeconds)
	{
	}

	private IEnumerator DoInvoke(Action a, int delayInSeconds)
	{
		return null;
	}

	private IEnumerator Process(WWW request, Action<string> responseHandler, Action<string> errorHandler, int maxTimeoutInSeconds)
	{
		return null;
	}
}

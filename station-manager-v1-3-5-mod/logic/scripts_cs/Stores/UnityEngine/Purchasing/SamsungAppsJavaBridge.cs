namespace UnityEngine.Purchasing;

internal class SamsungAppsJavaBridge : AndroidJavaProxy, ISamsungAppsCallback
{
	private ISamsungAppsCallback forwardTo;

	public SamsungAppsJavaBridge(ISamsungAppsCallback forwardTo)
		: base((string)null)
	{
	}

	public void OnTransactionsRestored(bool result)
	{
	}
}

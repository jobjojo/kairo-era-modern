namespace UnityEngine.Purchasing;

internal class EventQueue
{
	private IAsyncWebUtil m_AsyncUtil;

	private static EventQueue QueueInstance;

	internal ProfileData Profile;

	private string TrackingUrl;

	private string EventUrl;

	internal object ProfileDict;

	private EventQueue()
	{
	}

	public static EventQueue Instance()
	{
		return null;
	}

	internal void SetAdsUrl(string url)
	{
	}

	internal void SetIapUrl(string url)
	{
	}

	internal bool SendEvent(EventDestType dest, string json, string url = null, int? delayInSeconds = null)
	{
		return false;
	}

	internal bool SendEvent(string json)
	{
		return false;
	}
}

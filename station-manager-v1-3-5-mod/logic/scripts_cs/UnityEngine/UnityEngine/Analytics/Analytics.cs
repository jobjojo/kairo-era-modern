using System.Collections.Generic;

namespace UnityEngine.Analytics;

public static class Analytics
{
	private static UnityAnalyticsHandler s_UnityAnalyticsHandler;

	internal static UnityAnalyticsHandler GetUnityAnalyticsHandler()
	{
		return null;
	}

	public static AnalyticsResult Transaction(string productId, decimal amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService)
	{
		return AnalyticsResult.Ok;
	}

	public static AnalyticsResult CustomEvent(string customEventName, IDictionary<string, object> eventData)
	{
		return AnalyticsResult.Ok;
	}
}

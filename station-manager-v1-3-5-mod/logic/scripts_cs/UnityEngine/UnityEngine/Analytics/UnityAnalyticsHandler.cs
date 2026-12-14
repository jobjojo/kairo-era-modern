using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine.Analytics;

[StructLayout((LayoutKind)0)]
internal sealed class UnityAnalyticsHandler : IDisposable
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	[GeneratedByOldBindingsGenerator]
	internal void InternalCreate()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	internal void InternalDestroy()
	{
	}

	~UnityAnalyticsHandler()
	{
	}

	public void Dispose()
	{
	}

	internal AnalyticsResult Transaction(string productId, double amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService)
	{
		return AnalyticsResult.Ok;
	}

	[GeneratedByOldBindingsGenerator]
	private AnalyticsResult InternalTransaction(string productId, double amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService)
	{
		return AnalyticsResult.Ok;
	}

	public AnalyticsResult CustomEvent(string customEventName)
	{
		return AnalyticsResult.Ok;
	}

	public AnalyticsResult CustomEvent(CustomEventData eventData)
	{
		return AnalyticsResult.Ok;
	}

	[GeneratedByOldBindingsGenerator]
	private AnalyticsResult SendCustomEventName(string customEventName)
	{
		return AnalyticsResult.Ok;
	}

	[GeneratedByOldBindingsGenerator]
	private AnalyticsResult SendCustomEvent(CustomEventData eventData)
	{
		return AnalyticsResult.Ok;
	}
}

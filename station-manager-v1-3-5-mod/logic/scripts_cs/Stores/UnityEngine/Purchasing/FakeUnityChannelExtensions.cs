using System;

namespace UnityEngine.Purchasing;

public class FakeUnityChannelExtensions : IUnityChannelExtensions, IStoreExtension
{
	public void ValidateReceipt(string transactionId, Action<bool, string, string> callback)
	{
	}

	public string GetLastPurchaseError()
	{
		return null;
	}
}

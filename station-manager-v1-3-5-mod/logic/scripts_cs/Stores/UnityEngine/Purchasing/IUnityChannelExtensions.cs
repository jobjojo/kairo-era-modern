using System;

namespace UnityEngine.Purchasing;

public interface IUnityChannelExtensions : IStoreExtension
{
	void ValidateReceipt(string transactionId, Action<bool, string, string> callback);

	string GetLastPurchaseError();
}

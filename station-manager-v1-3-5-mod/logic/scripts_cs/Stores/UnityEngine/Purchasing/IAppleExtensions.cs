using System;

namespace UnityEngine.Purchasing;

public interface IAppleExtensions : IStoreExtension
{
	void RestoreTransactions(Action<bool> callback);

	void RegisterPurchaseDeferredListener(Action<Product> callback);
}

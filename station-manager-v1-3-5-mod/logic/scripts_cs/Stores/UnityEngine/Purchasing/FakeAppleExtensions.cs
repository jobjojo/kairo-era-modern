using System;

namespace UnityEngine.Purchasing;

internal class FakeAppleExtensions : IAppleExtensions, IStoreExtension
{
	public void RestoreTransactions(Action<bool> callback)
	{
	}

	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}
}

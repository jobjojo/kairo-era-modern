namespace UnityEngine.Purchasing;

internal class iOSStoreBindings : INativeAppleStore
{
	public string appReceipt => null;

	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
	{
	}

	public void RestoreTransactions()
	{
	}

	public void AddTransactionObserver()
	{
	}

	public void RetrieveProducts(string json)
	{
	}

	public void Purchase(string productJSON, string developerPayload)
	{
	}

	public void FinishTransaction(string productJSON, string transactionID)
	{
	}

	public void InterceptPromotionalPurchases()
	{
	}
}

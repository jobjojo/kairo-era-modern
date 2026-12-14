namespace UnityEngine.Purchasing;

internal class TizenStoreBindings : INativeTizenStore
{
	public void SetGroupId(string group)
	{
	}

	public void SetUnityPurchasingCallback(UnityNativePurchasingCallback AsyncCallback)
	{
	}

	public void RetrieveProducts(string json)
	{
	}

	public void Purchase(string productJSON, string developerPayload)
	{
	}

	public void FinishTransaction(string productJSON, string transactionId)
	{
	}
}

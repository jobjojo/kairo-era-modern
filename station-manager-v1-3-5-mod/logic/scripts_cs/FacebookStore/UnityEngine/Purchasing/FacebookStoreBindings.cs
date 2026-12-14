namespace UnityEngine.Purchasing;

internal class FacebookStoreBindings : INativeFacebookStore
{
	public bool Check()
	{
		return false;
	}

	public void Init()
	{
	}

	public void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback)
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
}

namespace UnityEngine.Purchasing;

internal class AndroidJavaStore
{
	private AndroidJavaObject m_Store;

	protected AndroidJavaObject GetStore()
	{
		return null;
	}

	public AndroidJavaStore(AndroidJavaObject store)
	{
	}

	public void RetrieveProducts(string json)
	{
	}

	public virtual void Purchase(string productJSON, string developerPayload)
	{
	}

	public void FinishTransaction(string productJSON, string transactionID)
	{
	}
}

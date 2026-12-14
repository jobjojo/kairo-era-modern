namespace UnityEngine.Purchasing;

internal interface INativeFacebookStore
{
	bool Check();

	void Init();

	void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback);
}

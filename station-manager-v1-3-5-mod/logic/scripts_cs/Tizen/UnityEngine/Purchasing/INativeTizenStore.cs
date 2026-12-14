namespace UnityEngine.Purchasing;

internal interface INativeTizenStore
{
	void SetUnityPurchasingCallback(UnityNativePurchasingCallback AsyncCallback);

	void SetGroupId(string group);
}

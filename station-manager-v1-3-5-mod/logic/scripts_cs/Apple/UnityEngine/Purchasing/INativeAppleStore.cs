namespace UnityEngine.Purchasing;

internal interface INativeAppleStore
{
	string appReceipt { get; }

	void SetUnityPurchasingCallback(UnityEngine.Purchasing.UnityPurchasingCallback AsyncCallback);

	void RestoreTransactions();

	void AddTransactionObserver();

	void InterceptPromotionalPurchases();
}

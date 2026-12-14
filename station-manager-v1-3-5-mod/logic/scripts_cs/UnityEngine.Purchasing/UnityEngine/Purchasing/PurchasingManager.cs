using System;
using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class PurchasingManager : IStoreCallback, IStoreController
{
	private IStore m_Store;

	private IInternalStoreListener m_Listener;

	private ILogger m_Logger;

	private TransactionLog m_TransactionLog;

	private string m_StoreName;

	private Action m_AdditionalProductsCallback;

	private Action<InitializationFailureReason> m_AdditionalProductsFailCallback;

	private bool initialized;

	public bool useTransactionLog { get; set; }

	public ProductCollection products { get; private set; }

	internal PurchasingManager(TransactionLog tDb, ILogger logger, IStore store, string storeName)
	{
	}

	public void InitiatePurchase(Product product)
	{
	}

	public void InitiatePurchase(string productId)
	{
	}

	public void InitiatePurchase(Product product, string developerPayload)
	{
	}

	public void InitiatePurchase(string purchasableId, string developerPayload)
	{
	}

	public void ConfirmPendingPurchase(Product product)
	{
	}

	public void OnPurchaseSucceeded(string id, string receipt, string transactionId)
	{
	}

	public void OnSetupFailed(InitializationFailureReason reason)
	{
	}

	public void OnPurchaseFailed(PurchaseFailureDescription description)
	{
	}

	public void OnProductsRetrieved(List<ProductDescription> products)
	{
	}

	private void ProcessPurchaseIfNew(Product product)
	{
	}

	private void CheckForInitialization()
	{
	}

	public void Initialize(IInternalStoreListener listener, HashSet<ProductDefinition> products)
	{
	}

	private string FormatUnifiedReceipt(string platformReceipt, string transactionId)
	{
		return null;
	}
}

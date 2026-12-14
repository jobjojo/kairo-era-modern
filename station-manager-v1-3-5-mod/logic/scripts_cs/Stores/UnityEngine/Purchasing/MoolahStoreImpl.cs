using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class MoolahStoreImpl : MonoBehaviour, IStore, IMoolahExtension, IStoreExtension, IMoolahConfiguration, IStoreConfiguration
{
	private static readonly string pollingPath;

	private static readonly string requestAuthCodePath;

	private static readonly string requestRestoreTransactionUrl;

	private static readonly string requestValidateReceiptUrl;

	private static readonly string requestProductValidateUrl;

	private IStoreCallback m_callback;

	private bool isNeedPolling;

	private string m_CurrentStoreProductID;

	private bool isRequestAuthCodeing;

	private string m_appKey;

	private string m_hashKey;

	private string m_notificationURL;

	private CloudMoolahMode m_mode;

	private string m_CustomerID;

	public string appKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string hashKey
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string notificationURL
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void Initialize(IStoreCallback m_callback)
	{
	}

	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefinitions)
	{
	}

	private int GetProductTypeIndex(ProductType type)
	{
		return 0;
	}

	private void VaildateProductProcess(bool state, string result)
	{
	}

	private string GetCurrentString(object obj)
	{
		return null;
	}

	private IEnumerator VaildateProduct(string appkey, string productInfo, Action<bool, string> result)
	{
		return null;
	}

	private void RetrieveProductsSucceeded(List<ProductDescription> products)
	{
	}

	private void RetrieveProductsFailed(InitializationFailureReason reason)
	{
	}

	public void ClosePayWebView(string result)
	{
	}

	private void PurchaseRusult(string resultJson)
	{
	}

	public void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	private string DeviceUniqueIdentifier()
	{
		return null;
	}

	private void RequestAuthCode(string productID, string payload, Action<string, string, string> succeed, Action<string, string> failed)
	{
	}

	private IEnumerator RequestAuthCode(WWWForm wf, string productID, string transactionId, Action<string, string, string> succeed, Action<string, string> failed)
	{
		return null;
	}

	private IEnumerator StartPurchasePolling(string authGlobal, string transactionId, Action<string, string, string> purchaseSucceed, Action<string, PurchaseFailureReason, string> purchaseFailed)
	{
		return null;
	}

	public void PurchaseSucceed(string storeSpecificId, string receipt, string transactionId)
	{
	}

	public void PurchaseFailed(string storeSpecificId, PurchaseFailureReason reason, string msg)
	{
	}

	public void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	private string GetStringMD5(string md5String)
	{
		return null;
	}

	public void SetMode(CloudMoolahMode mode)
	{
	}

	private CloudMoolahMode GetMode()
	{
		return CloudMoolahMode.Production;
	}

	public void RestoreTransactionID(Action<RestoreTransactionIDState> result)
	{
	}

	private IEnumerator RestoreTransactionIDProcess(Action<RestoreTransactionIDState> result)
	{
		return null;
	}

	public void ValidateReceipt(string transactionId, string receipt, Action<string, ValidateReceiptState, string> result)
	{
	}

	private IEnumerator ValidateReceiptProcess(string transactionId, string receipt, Action<string, ValidateReceiptState, string> result)
	{
		return null;
	}
}

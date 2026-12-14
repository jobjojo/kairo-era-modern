using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.ChannelPurchase;

namespace UnityEngine.Purchasing;

internal class UnityChannelBindings : IPurchaseListener, INativeUnityChannelStore
{
	protected Action<bool, string> m_PurchaseCallback;

	protected string m_PurchaseGuid;

	protected Dictionary<string, List<Action<bool, string, string>>> m_ValidateCallbacks;

	protected Dictionary<string, List<Action<bool, string, string>>> m_PurchaseConfirmCallbacks;

	public void OnPurchase(PurchaseInfo purchaseInfo)
	{
	}

	public void OnPurchaseFailed(string message, PurchaseInfo purchaseInfo)
	{
	}

	public void OnPurchaseRepeated(string productCode)
	{
	}

	public void OnPurchaseConfirm(string transactionId)
	{
	}

	public void OnPurchaseConfirmFailed(string transactionId, string message)
	{
	}

	protected void OnPurchaseConfirmCallbackDispatcher(string transactionId, bool result, string param1, string param2)
	{
	}

	public void OnReceiptValidate(ReceiptInfo receiptInfo)
	{
	}

	public void OnReceiptValidateFailed(string transactionId, string message)
	{
	}

	protected void OnReceiptValidateCallbackDispatcher(string transactionId, bool result, string param1, string param2)
	{
	}

	protected void OnResponseCallbackDispatcher(string transactionId, bool result, string param1, string param2, Dictionary<string, List<Action<bool, string, string>>> callbackDictionary)
	{
	}

	public void Purchase(string productId, Action<bool, string> callback, string developerPayload = null)
	{
	}

	public void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<bool, string> callback)
	{
	}

	public void ValidateReceipt(string transactionId, Action<bool, string, string> callback)
	{
	}

	protected void RequestUniquely(string transactionId, Action<bool, string, string> callback, Dictionary<string, List<Action<bool, string, string>>> callbackDictionary, Action requestAction)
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

	internal static Dictionary<string, string> PurchaseInfoToDictionary(PurchaseInfo purchaseInfo)
	{
		return null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class UnityChannelImpl : JSONStore, IUnityChannelExtensions, IStoreExtension, IUnityChannelConfiguration, IStoreConfiguration
{
	protected INativeUnityChannelStore m_Bindings;

	protected string m_LastPurchaseError;

	public bool fetchReceiptPayloadOnPurchase { get; set; }

	public void SetNativeStore(INativeUnityChannelStore unityChannelBindings)
	{
	}

	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
	{
	}

	public override void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	private void extractDeveloperPayload(Dictionary<string, object> dic, string signData)
	{
	}

	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	public void ValidateReceipt(string transactionIdentifier, Action<bool, string, string> callback)
	{
	}

	public string GetLastPurchaseError()
	{
		return null;
	}
}

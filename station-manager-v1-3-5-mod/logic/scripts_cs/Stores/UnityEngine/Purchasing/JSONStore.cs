using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class JSONStore : AbstractStore, IUnityCallback, IManagedStoreExtensions, IStoreExtension, IStoreInternal, IManagedStoreConfig, IStoreConfiguration
{
	private StoreCatalogImpl m_managedStore;

	protected IStoreCallback unity;

	private UnityEngine.Purchasing.INativeStore store;

	private List<ProductDefinition> m_storeCatalog;

	private bool isManagedStoreEnabled;

	private static MethodInfo analyticsCustomEventMethodInfo;

	private StandardPurchasingModule m_Module;

	private HashSet<ProductDefinition> m_BuilderProducts;

	private ILogger m_Logger;

	private EventQueue m_EventQueue;

	private Dictionary<string, object> promoPayload;

	private bool catalogDisabled;

	private bool testStore;

	private string iapBaseUrl;

	private string eventBaseUrl;

	public void SetNativeStore(UnityEngine.Purchasing.INativeStore native)
	{
	}

	void IStoreInternal.SetModule(StandardPurchasingModule module)
	{
	}

	public override void Initialize(IStoreCallback callback)
	{
	}

	public override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
	{
	}

	internal void ProcessManagedStoreResponse(List<ProductDefinition> storeProducts)
	{
	}

	public override void Purchase(ProductDefinition product, string developerPayload)
	{
	}

	public override void FinishTransaction(ProductDefinition product, string transactionId)
	{
	}

	public void OnSetupFailed(string reason)
	{
	}

	public virtual void OnProductsRetrieved(string json)
	{
	}

	public void OnPurchaseSucceeded(string id, string receipt, string transactionID)
	{
	}

	public void OnPurchaseFailed(string json)
	{
	}

	public void OnPurchaseFailed(PurchaseFailureDescription failure, string json = null)
	{
	}

	private string FormatUnifiedReceipt(string platformReceipt, string transactionId)
	{
		return null;
	}
}

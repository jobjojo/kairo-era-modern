using System;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UnityEngine.Purchasing;

public class IAPButton : MonoBehaviour
{
	public enum ButtonType
	{
		Purchase = 0,
		Restore = 1
	}

	[Serializable]
	public class OnPurchaseCompletedEvent : UnityEvent<Product>
	{
	}

	[Serializable]
	public class OnPurchaseFailedEvent : UnityEvent<Product, PurchaseFailureReason>
	{
	}

	public class IAPButtonStoreManager : IStoreListener
	{
		private static IAPButtonStoreManager instance;

		private ProductCatalog catalog;

		private List<IAPButton> activeButtons;

		private List<IAPListener> activeListeners;

		protected IStoreController controller;

		protected IExtensionProvider extensions;

		public static IAPButtonStoreManager Instance => null;

		public IStoreController StoreController => null;

		public IExtensionProvider ExtensionProvider => null;

		private IAPButtonStoreManager()
		{
		}

		public bool HasProductInCatalog(string productID)
		{
			return false;
		}

		public Product GetProduct(string productID)
		{
			return null;
		}

		public void AddButton(IAPButton button)
		{
		}

		public void RemoveButton(IAPButton button)
		{
		}

		public void AddListener(IAPListener listener)
		{
		}

		public void RemoveListener(IAPListener listener)
		{
		}

		public void InitiatePurchase(string productID)
		{
		}

		public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
		{
		}

		public void OnInitializeFailed(InitializationFailureReason error)
		{
		}

		public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
		{
			return PurchaseProcessingResult.Complete;
		}

		public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
		{
		}
	}

	[HideInInspector]
	public string productId;

	public ButtonType buttonType;

	public bool consumePurchase;

	public OnPurchaseCompletedEvent onPurchaseComplete;

	public OnPurchaseFailedEvent onPurchaseFailed;

	public Text titleText;

	public Text descriptionText;

	public Text priceText;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void PurchaseProduct()
	{
	}

	private void Restore()
	{
	}

	private void OnTransactionsRestored(bool success)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
	{
	}

	private void UpdateText()
	{
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Store;
using UnityEngine.UI;

public class IAPDemo : MonoBehaviour, IStoreListener
{
	[Serializable]
	public class UnityChannelPurchaseError
	{
		public string error;

		public UnityChannelPurchaseInfo purchaseInfo;
	}

	[Serializable]
	public class UnityChannelPurchaseInfo
	{
		public string productCode;

		public string gameOrderId;

		public string orderQueryToken;
	}

	private class UnityChannelLoginHandler : ILoginListener
	{
		internal Action initializeSucceededAction;

		internal Action<string> initializeFailedAction;

		internal Action<UserInfo> loginSucceededAction;

		internal Action<string> loginFailedAction;

		public void OnInitialized()
		{
		}

		public void OnInitializeFailed(string message)
		{
		}

		public void OnLogin(UserInfo userInfo)
		{
		}

		public void OnLoginFailed(string message)
		{
		}
	}

	private IStoreController m_Controller;

	private IAppleExtensions m_AppleExtensions;

	private IMoolahExtension m_MoolahExtensions;

	private ISamsungAppsExtensions m_SamsungExtensions;

	private IMicrosoftExtensions m_MicrosoftExtensions;

	private IUnityChannelExtensions m_UnityChannelExtensions;

	private bool m_IsGooglePlayStoreSelected;

	private bool m_IsSamsungAppsStoreSelected;

	private bool m_IsCloudMoolahStoreSelected;

	private bool m_IsUnityChannelSelected;

	private string m_LastTransactionID;

	private bool m_IsLoggedIn;

	private UnityChannelLoginHandler unityChannelLoginHandler;

	private bool m_FetchReceiptPayloadOnPurchase;

	private bool m_PurchaseInProgress;

	private Dictionary<string, IAPDemoProductUI> m_ProductUIs;

	public GameObject productUITemplate;

	public RectTransform contentRect;

	public Button restoreButton;

	public Button loginButton;

	public Button validateButton;

	public Text versionText;

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product item, PurchaseFailureReason r)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	public void Awake()
	{
	}

	private void OnTransactionsRestored(bool success)
	{
	}

	private void OnDeferred(Product item)
	{
	}

	private void InitUI(IEnumerable<Product> items)
	{
	}

	public void PurchaseButtonClick(string productID)
	{
	}

	public void RestoreButtonClick()
	{
	}

	public void LoginButtonClick()
	{
	}

	public void ValidateButtonClick()
	{
	}

	private void ClearProductUIs()
	{
	}

	private void AddProductUIs(Product[] products)
	{
	}

	private void UpdateProductUI(Product p)
	{
	}

	private void UpdateProductPendingUI(Product p, int secondsRemaining)
	{
	}

	private bool NeedRestoreButton()
	{
		return false;
	}

	private bool NeedLoginButton()
	{
		return false;
	}

	private bool NeedValidateButton()
	{
		return false;
	}

	private void LogProductDefinitions()
	{
	}
}

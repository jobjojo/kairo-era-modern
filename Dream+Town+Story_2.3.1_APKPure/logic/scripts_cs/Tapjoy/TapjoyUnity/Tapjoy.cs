using System.Collections.Generic;

namespace TapjoyUnity;

public class Tapjoy
{
	public delegate void OnConnectSuccessHandler();

	public delegate void OnConnectFailureHandler();

	public delegate void OnSetUserIDSuccessHandler();

	public delegate void OnSetUserIDFailureHandler(string errorMessage);

	public delegate void OnGetCurrencyBalanceResponseHandler(string currencyName, int balance);

	public delegate void OnGetCurrencyBalanceResponseFailureHandler(string errorMessage);

	public delegate void OnSpendCurrencyResponseHandler(string currencyName, int balance);

	public delegate void OnSpendCurrencyResponseFailureHandler(string errorMessage);

	public delegate void OnAwardCurrencyResponseHandler(string currencyName, int balance);

	public delegate void OnAwardCurrencyResponseFailureHandler(string errorMessage);

	public delegate void OnEarnedCurrencyHandler(string currencyName, int amount);

	public delegate void OnVideoStartHandler();

	public delegate void OnVideoErrorHandler(string errorMessage);

	public delegate void OnVideoCompleteHandler();

	internal const string VERSION_NAME = "12.10.0";

	private static bool _isConnected;

	private static OnConnectSuccessHandler OnConnectSuccessInvoker;

	private static OnConnectSuccessHandler OnConnectSuccessInternalInvoker;

	private static OnConnectFailureHandler OnConnectFailureInvoker;

	private static OnConnectFailureHandler OnConnectFailureInternalInvoker;

	private static OnSetUserIDSuccessHandler OnSetUserIDSuccessInvoker;

	private static OnSetUserIDFailureHandler OnSetUserIDFailureInvoker;

	private static OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponseInvoker;

	private static OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailureInvoker;

	private static OnSpendCurrencyResponseHandler OnSpendCurrencyResponseInvoker;

	private static OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailureInvoker;

	private static OnAwardCurrencyResponseHandler OnAwardCurrencyResponseInvoker;

	private static OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailureInvoker;

	private static OnEarnedCurrencyHandler OnEarnedCurrencyInvoker;

	private static OnVideoStartHandler OnVideoStartInvoker;

	private static OnVideoErrorHandler OnVideoErrorInvoker;

	private static OnVideoCompleteHandler OnVideoCompleteInvoker;

	public static string Version => null;

	public static bool IsConnected
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static event OnConnectSuccessHandler OnConnectSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static event OnConnectSuccessHandler OnConnectSuccessInternal
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnConnectFailureHandler OnConnectFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static event OnConnectFailureHandler OnConnectFailureInternal
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetUserIDSuccessHandler OnSetUserIDSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSetUserIDFailureHandler OnSetUserIDFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnGetCurrencyBalanceResponseHandler OnGetCurrencyBalanceResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnGetCurrencyBalanceResponseFailureHandler OnGetCurrencyBalanceResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSpendCurrencyResponseHandler OnSpendCurrencyResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnSpendCurrencyResponseFailureHandler OnSpendCurrencyResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnAwardCurrencyResponseHandler OnAwardCurrencyResponse
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnAwardCurrencyResponseFailureHandler OnAwardCurrencyResponseFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnEarnedCurrencyHandler OnEarnedCurrency
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnVideoStartHandler OnVideoStart
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnVideoErrorHandler OnVideoError
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnVideoCompleteHandler OnVideoComplete
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void Connect()
	{
	}

	public static void Connect(string sdkKey)
	{
	}

	public static void Connect(string sdkKey, Dictionary<string, object> connectFlags)
	{
	}

	public static void SetDebugEnabled(bool enable)
	{
	}

	public static void SubjectToGDPR(bool subject)
	{
	}

	public static void SetUserConsent(string consent)
	{
	}

	public static void BelowConsentAge(bool isBelowConsentAge)
	{
	}

	public static void OptOutAdvertisingID(bool optOut)
	{
	}

	public static void ActionComplete(string actionID)
	{
	}

	public static void SetAppDataVersion(string dataVersion)
	{
	}

	public static void SetUserID(string userId)
	{
	}

	public static void SetCustomParameter(string customParam)
	{
	}

	public static string GetCustomParameter()
	{
		return null;
	}

	public static void SetUserLevel(int userLevel)
	{
	}

	public static void SetUserFriendCount(int friendCount)
	{
	}

	public static void SetUserCohortVariable(int variableIndex, string value)
	{
	}

	public static void ClearUserTags()
	{
	}

	public static List<string> GetUserTags()
	{
		return null;
	}

	public static void AddUserTag(string tag)
	{
	}

	public static void RemoveUserTag(string tag)
	{
	}

	public static void TrackEvent(string name, long value = 0L)
	{
	}

	public static void TrackEvent(string category, string name, long value)
	{
	}

	public static void TrackEvent(string category, string name, string parameter1, string parameter2 = null, long value = 0L)
	{
	}

	public static void TrackEvent(string category, string name, string parameter1, string parameter2, string value1Name, long value1, string value2Name = null, long value2 = 0L, string value3Name = null, long value3 = 0L)
	{
	}

	public static void TrackPurchase(string productId, string currencyCode, double productPrice, string campaignId = null)
	{
	}

	public static void TrackPurchaseInGooglePlayStore(string skuDetails, string purchaseData, string dataSignature, string campaignId = null)
	{
	}

	public static void TrackPurchaseInAppleAppStore(string productId, string currencyCode, double productPrice, string transactionId, string campaignId = null)
	{
	}

	public static bool IsPushNotificationDisabled()
	{
		return false;
	}

	public static void SetPushNotificationDisabled(bool disabled)
	{
	}

	public static void SetDeviceToken(string deviceToken)
	{
	}

	public static void SetReceiveRemoteNotification(Dictionary<string, string> remoteMessage)
	{
	}

	public static void ActivateInstallReferrerClient()
	{
	}

	public static void SetInstallReferrer(string referrer)
	{
	}

	public static void AwardCurrency(int amount)
	{
	}

	public static void GetCurrencyBalance()
	{
	}

	public static void SpendCurrency(int amount)
	{
	}

	public static float GetCurrencyMultiplier()
	{
		return 0f;
	}

	public static void SetCurrencyMultiplier(float multiplier)
	{
	}

	public static string GetSupportURL()
	{
		return null;
	}

	public static string GetSupportURL(string currencyID)
	{
		return null;
	}

	public static void ShowDefaultEarnedCurrencyAlert()
	{
	}

	internal static void DispatchConnectEvent(string connectCallbackMethod)
	{
	}

	internal static void DispatchSetUserIDEvent(string commaDelimitedMessage)
	{
	}

	internal static void DispatchCurrencyEvent(string commaDelimitedMessage)
	{
	}

	internal static void DispatchVideoEvent(string commaDelimitedMessage)
	{
	}
}

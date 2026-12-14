using System;
using System.Collections.Generic;

namespace TapjoyUnity;

public class TJPlacement
{
	public delegate void OnRequestSuccessHandler(TJPlacement placement);

	public delegate void OnRequestFailureHandler(TJPlacement placement, string error);

	public delegate void OnContentReadyHandler(TJPlacement placement);

	public delegate void OnContentShowHandler(TJPlacement placement);

	public delegate void OnContentDismissHandler(TJPlacement placement);

	public delegate void OnClickHandler(TJPlacement placement);

	public delegate void OnPurchaseRequestHandler(TJPlacement placement, TJActionRequest request, string productId);

	public delegate void OnRewardRequestHandler(TJPlacement placement, TJActionRequest request, string itemId, int quantity);

	public delegate void OnVideoStartHandler(TJPlacement placement);

	public delegate void OnVideoErrorHandler(TJPlacement placement, string errorMessage);

	public delegate void OnVideoCompleteHandler(TJPlacement placement);

	private static Dictionary<string, WeakReference> placementDictionary;

	private string _placementName;

	private string _guid;

	internal static TapjoyAction<string> OnShowContentCalled;

	private static OnRequestSuccessHandler OnRequestSuccessInvoker;

	private static OnRequestFailureHandler OnRequestFailureInvoker;

	private static OnContentReadyHandler OnContentReadyInvoker;

	private static OnContentShowHandler OnContentShowInvoker;

	private static OnContentDismissHandler OnContentDismissInvoker;

	private static OnClickHandler OnClickInvoker;

	private static OnPurchaseRequestHandler OnPurchaseRequestInvoker;

	private static OnRewardRequestHandler OnRewardRequestInvoker;

	private static OnVideoStartHandler OnVideoStartInvoker;

	private static OnVideoErrorHandler OnVideoErrorInvoker;

	private static OnVideoCompleteHandler OnVideoCompleteInvoker;

	public static event OnRequestSuccessHandler OnRequestSuccess
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnRequestFailureHandler OnRequestFailure
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentReadyHandler OnContentReady
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentShowHandler OnContentShow
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnContentDismissHandler OnContentDismiss
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnClickHandler OnClick
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnPurchaseRequestHandler OnPurchaseRequest
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event OnRewardRequestHandler OnRewardRequest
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

	private TJPlacement(string placementName)
	{
	}

	~TJPlacement()
	{
	}

	public static TJPlacement CreatePlacement(string placementName)
	{
		return null;
	}

	public static void DismissContent()
	{
	}

	public void RequestContent()
	{
	}

	public void ShowContent()
	{
	}

	public bool IsContentAvailable()
	{
		return false;
	}

	public bool IsContentReady()
	{
		return false;
	}

	public string GetName()
	{
		return null;
	}

	internal static void DispatchPlacementEvent(string commaDelimitedMessage)
	{
	}

	internal static void DispatchPlacementVideoEvent(string commaDelimitedMessage)
	{
	}
}

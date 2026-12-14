using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TapjoyUnity.Internal;

public class TapjoyComponent : MonoBehaviour
{
	private enum InternalEventType
	{
		RemovePlacement = 0,
		RemoveActionRequest = 1
	}

	private struct InternalEvent(InternalEventType _type, string _data)
	{
		public InternalEventType type = InternalEventType.RemovePlacement;

		public string data = null;
	}

	private const string GAME_OBJECT_NAME = "TapjoyUnity";

	private const string DISABLE_ADVERTISING_ID_CHECK = "TJC_OPTION_DISABLE_ADVERTISING_ID_CHECK";

	private static bool applicationPaused;

	private static bool isConnecting;

	private static bool triedConnecting;

	private static PlatformSettings app;

	private static GameObject singletonGameObject;

	private Dictionary<string, object> lastConnectFlags;

	private static Queue events;

	[HideInInspector]
	public TapjoySettings settings;

	public static TapjoyComponent FindInstance()
	{
		return null;
	}

	private void Awake()
	{
	}

	private void OnApiBindingSet()
	{
	}

	private void EnsureSingleton()
	{
	}

	internal void Reconnect()
	{
	}

	internal bool ConnectManually()
	{
		return false;
	}

	internal bool ConnectManually(string sdkKey)
	{
		return false;
	}

	internal bool ConnectManually(string sdkKey, Dictionary<string, object> flags)
	{
		return false;
	}

	private bool ConnectInternal(Dictionary<string, object> connectFlags)
	{
		return false;
	}

	private void OnDestroy()
	{
	}

	private void HandleOnConnectSuccess()
	{
	}

	private void HandleOnConnectFailure()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void OnNativeConnectCallback(string commaDelimitedMessage)
	{
	}

	private void OnNativeSetUserIDCallback(string commaDelimitedMessage)
	{
	}

	private void OnNativeCurrencyCallback(string commaDelimitedMessage)
	{
	}

	private void OnNativePlacementCallback(string commaDelimitedMessage)
	{
	}

	private void OnNativeVideoCallback(string commaDelimitedMessage)
	{
	}

	private void OnNativePlacementVideoCallback(string commaDelimitedMessage)
	{
	}

	public static void RemovePlacement(string placementID)
	{
	}

	public static void RemoveActionRequest(string requestID)
	{
	}
}

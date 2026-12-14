using System;
using System.Collections;
using System.Collections.Generic;
using Uniject;

namespace UnityEngine.Purchasing.Extension;

[HideInInspector]
internal class UnityUtil : MonoBehaviour, IUtil
{
	private static List<Action> s_Callbacks;

	private static bool s_CallbacksPending;

	private static List<RuntimePlatform> s_PcControlledPlatforms;

	private List<Action<bool>> pauseListeners;

	public DateTime currentTime => default;

	public string persistentDataPath => null;

	public RuntimePlatform platform => RuntimePlatform.OSXEditor;

	public bool isEditor => false;

	public string deviceModel => null;

	public string deviceName => null;

	public DeviceType deviceType => DeviceType.Unknown;

	public string operatingSystem => null;

	public T[] GetAnyComponentsOfType<T>() where T : class
	{
		return null;
	}

	object IUtil.InitiateCoroutine(IEnumerator start)
	{
		return null;
	}

	void IUtil.InitiateCoroutine(IEnumerator start, int delay)
	{
	}

	public void RunOnMainThread(Action runnable)
	{
	}

	public object GetWaitForSeconds(int seconds)
	{
		return null;
	}

	private void Start()
	{
	}

	public static T FindInstanceOfType<T>() where T : MonoBehaviour
	{
		return null;
	}

	public static T LoadResourceInstanceOfType<T>() where T : MonoBehaviour
	{
		return null;
	}

	public static bool PcPlatform()
	{
		return false;
	}

	public static void DebugLog(string message, params object[] args)
	{
	}

	private IEnumerator DelayedCoroutine(IEnumerator coroutine, int delay)
	{
		return null;
	}

	private void Update()
	{
	}

	public void AddPauseListener(Action<bool> runnable)
	{
	}

	public void OnApplicationPause(bool paused)
	{
	}
}

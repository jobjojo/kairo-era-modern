using System;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class SamsungAppsStoreExtensions : AndroidJavaProxy, ISamsungAppsCallback, ISamsungAppsExtensions, IStoreExtension, ISamsungAppsConfiguration, IStoreConfiguration
{
	private Action<bool> m_RestoreCallback;

	private AndroidJavaObject m_Java;

	public SamsungAppsStoreExtensions()
		: base((string)null)
	{
	}

	public void SetAndroidJavaObject(AndroidJavaObject java)
	{
	}

	public void SetMode(SamsungAppsMode mode)
	{
	}

	public void RestoreTransactions(Action<bool> callback)
	{
	}

	public void OnTransactionsRestored(bool result)
	{
	}
}

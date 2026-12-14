using System.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public class StandardPurchasingModule : AbstractPurchasingModule, IAndroidStoreSelection, IStoreConfiguration
{
	internal class StoreInstance
	{
		internal string storeName { get; }

		internal IStore instance { get; }

		internal StoreInstance(string name, IStore instance)
		{
		}
	}

	private class MicrosoftConfiguration : IMicrosoftConfiguration, IStoreConfiguration
	{
		private bool useMock;

		private StandardPurchasingModule module;

		public bool useMockBillingSystem
		{
			set
			{
			}
		}

		public MicrosoftConfiguration(StandardPurchasingModule module)
		{
		}
	}

	private AppStore m_AppStorePlatform;

	private INativeStoreProvider m_NativeStoreProvider;

	private RuntimePlatform m_RuntimePlatform;

	private IUtil m_Util;

	internal ILogger m_Logger;

	private bool m_UseCloudCatalog;

	private static StandardPurchasingModule ModuleInstance;

	private static Dictionary<AppStore, string> AndroidStoreNameMap;

	private CloudCatalogImpl m_CloudCatalog;

	private WinRTStore windowsStore;

	internal StoreInstance storeInstance { get; private set; }

	public AppStore appStore => AppStore.NotSpecified;

	public FakeStoreUIMode useFakeStoreUIMode { get; set; }

	public bool useFakeStoreAlways { get; set; }

	internal StandardPurchasingModule(IUtil util, ILogger logger, INativeStoreProvider nativeStoreProvider, RuntimePlatform platform, AppStore android, bool useCloudCatalog)
	{
	}

	public static StandardPurchasingModule Instance()
	{
		return null;
	}

	public static StandardPurchasingModule Instance(AppStore androidStore)
	{
		return null;
	}

	public override void Configure()
	{
	}

	private StoreInstance InstantiateStore()
	{
		return null;
	}

	private IStore InstantiateAndroid()
	{
		return null;
	}

	private IStore InstantiateUnityChannel()
	{
		return null;
	}

	private IStore InstantiateAndroidHelper(JSONStore store)
	{
		return null;
	}

	private UnityEngine.Purchasing.INativeStore GetAndroidNativeStore(JSONStore store)
	{
		return null;
	}

	private IStore InstantiateCloudMoolah()
	{
		return null;
	}

	private IStore InstantiateApple()
	{
		return null;
	}

	private void UseMockWindowsStore(bool value)
	{
	}

	private IStore instantiateWindowsStore()
	{
		return null;
	}

	private IStore InstantiateTizen()
	{
		return null;
	}

	private IStore InstantiateFacebook()
	{
		return null;
	}

	private IStore InstantiateFakeStore()
	{
		return null;
	}
}

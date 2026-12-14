using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class NativeStoreProvider : INativeStoreProvider
{
	public UnityEngine.Purchasing.INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
	{
		return null;
	}

	private UnityEngine.Purchasing.INativeStore GetAndroidStoreHelper(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util)
	{
		return null;
	}

	public UnityEngine.Purchasing.INativeAppleStore GetStorekit(IUnityCallback callback)
	{
		return null;
	}

	public UnityEngine.Purchasing.INativeTizenStore GetTizenStore(IUnityCallback callback, IPurchasingBinder binder)
	{
		return null;
	}

	public UnityEngine.Purchasing.INativeFacebookStore GetFacebookStore()
	{
		return null;
	}
}

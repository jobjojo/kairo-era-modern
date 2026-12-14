using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal interface INativeStoreProvider
{
	UnityEngine.Purchasing.INativeStore GetAndroidStore(IUnityCallback callback, AppStore store, IPurchasingBinder binder, IUtil util);

	UnityEngine.Purchasing.INativeAppleStore GetStorekit(IUnityCallback callback);

	UnityEngine.Purchasing.INativeTizenStore GetTizenStore(IUnityCallback callback, IPurchasingBinder binder);

	UnityEngine.Purchasing.INativeFacebookStore GetFacebookStore();
}

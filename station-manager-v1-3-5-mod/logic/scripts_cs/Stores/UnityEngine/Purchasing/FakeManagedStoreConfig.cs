using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class FakeManagedStoreConfig : IManagedStoreConfig, IStoreConfiguration
{
	private bool catalogDisabled;

	private bool testStore;

	private string iapBaseUrl;

	private string eventBaseUrl;
}

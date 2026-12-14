using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public interface IMoolahConfiguration : IStoreConfiguration
{
	string appKey { set; }

	string hashKey { set; }

	void SetMode(CloudMoolahMode mode);
}

using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class FakeMoolahConfiguration : IMoolahConfiguration, IStoreConfiguration
{
	private string m_appKey;

	private string m_hashKey;

	public string appKey
	{
		set
		{
		}
	}

	public string hashKey
	{
		set
		{
		}
	}

	public void SetMode(CloudMoolahMode mode)
	{
	}
}

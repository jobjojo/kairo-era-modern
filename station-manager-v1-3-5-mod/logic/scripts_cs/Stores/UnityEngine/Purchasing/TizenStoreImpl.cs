using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class TizenStoreImpl : JSONStore, ITizenStoreConfiguration, IStoreConfiguration
{
	private static TizenStoreImpl instance;

	private UnityEngine.Purchasing.INativeTizenStore m_Native;

	public TizenStoreImpl(IUtil util)
	{
	}

	public void SetNativeStore(UnityEngine.Purchasing.INativeTizenStore tizen)
	{
	}

	public void SetGroupId(string group)
	{
	}

	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}

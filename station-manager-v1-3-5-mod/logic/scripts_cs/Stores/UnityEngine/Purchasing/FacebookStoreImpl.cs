using Uniject;

namespace UnityEngine.Purchasing;

internal class FacebookStoreImpl : JSONStore
{
	private UnityEngine.Purchasing.INativeFacebookStore m_Native;

	private static IUtil util;

	private static FacebookStoreImpl instance;

	public FacebookStoreImpl(IUtil util)
	{
	}

	public void SetNativeStore(UnityEngine.Purchasing.INativeFacebookStore facebook)
	{
	}

	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}

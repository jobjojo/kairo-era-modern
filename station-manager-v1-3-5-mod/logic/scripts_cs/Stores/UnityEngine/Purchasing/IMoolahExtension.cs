using System;

namespace UnityEngine.Purchasing;

public interface IMoolahExtension : IStoreExtension
{
	void RestoreTransactionID(Action<RestoreTransactionIDState> result);
}

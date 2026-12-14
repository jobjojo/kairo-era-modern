using System;

namespace UnityEngine.Purchasing;

internal class FakeMoolahExtensions : IMoolahExtension, IStoreExtension
{
	public void RestoreTransactionID(Action<RestoreTransactionIDState> result)
	{
	}
}

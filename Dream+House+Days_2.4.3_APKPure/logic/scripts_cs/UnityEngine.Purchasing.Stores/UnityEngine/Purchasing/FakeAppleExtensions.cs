using System;

namespace UnityEngine.Purchasing;

internal class FakeAppleExtensions : IAppleExtensions, IStoreExtension
{
	[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
	public void RestoreTransactions(Action<bool>? callback)
	{
	}
}

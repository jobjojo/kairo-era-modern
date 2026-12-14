using System;

namespace UnityEngine.Purchasing;

public interface IAppleExtensions : IStoreExtension
{
	[Obsolete("RestoreTransactions(Action<bool> callback) is deprecated, please use RestoreTransactions(Action<bool, string> callback) instead.")]
	void RestoreTransactions(Action<bool> callback);
}

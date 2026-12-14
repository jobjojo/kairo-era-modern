using System;
using Uniject;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

internal class AppleStoreImpl : JSONStore, IAppleExtensions, IStoreExtension, IAppleConfiguration, IStoreConfiguration
{
	private Action<Product> m_DeferredCallback;

	private Action m_RefreshReceiptError;

	private Action<string> m_RefreshReceiptSuccess;

	private Action<bool> m_RestoreCallback;

	private Action<Product> m_PromotionalPurchaseCallback;

	private UnityEngine.Purchasing.INativeAppleStore m_Native;

	private static IUtil util;

	private static AppleStoreImpl instance;

	public AppleStoreImpl(IUtil util)
	{
	}

	public void SetNativeStore(UnityEngine.Purchasing.INativeAppleStore apple)
	{
	}

	public override void OnProductsRetrieved(string json)
	{
	}

	public void RestoreTransactions(Action<bool> callback)
	{
	}

	public void RegisterPurchaseDeferredListener(Action<Product> callback)
	{
	}

	public void OnPurchaseDeferred(string productId)
	{
	}

	public void OnPromotionalPurchaseAttempted(string productId)
	{
	}

	public void OnTransactionsRestoredSuccess()
	{
	}

	public void OnTransactionsRestoredFail(string error)
	{
	}

	public void OnAppReceiptRetrieved(string receipt)
	{
	}

	public void OnAppReceiptRefreshedFailed()
	{
	}

	private static void MessageCallback(string subject, string payload, string receipt, string transactionId)
	{
	}

	private void ProcessMessage(string subject, string payload, string receipt, string transactionId)
	{
	}
}

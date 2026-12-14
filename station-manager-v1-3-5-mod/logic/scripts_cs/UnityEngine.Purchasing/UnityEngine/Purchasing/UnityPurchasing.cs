using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing;

public abstract class UnityPurchasing
{
	public static void Initialize(IStoreListener listener, ConfigurationBuilder builder)
	{
	}

	internal static void Initialize(IStoreListener listener, ConfigurationBuilder builder, ILogger logger, string persistentDatapath, IUnityAnalytics analytics, CloudCatalogManager catalog)
	{
	}

	internal static void FetchAndMergeProducts(bool useCatalog, HashSet<ProductDefinition> localProductSet, CloudCatalogManager catalog, Action<HashSet<ProductDefinition>> callback)
	{
	}

	private static CloudCatalogManager InstantiateCatalog(string storeName)
	{
		return null;
	}
}

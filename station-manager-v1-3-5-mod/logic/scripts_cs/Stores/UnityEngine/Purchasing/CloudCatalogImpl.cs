using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing;

public class CloudCatalogImpl
{
	private IAsyncWebUtil m_AsyncUtil;

	private string m_CacheFileName;

	private ILogger m_Logger;

	private string m_CatalogURL;

	private string m_StoreName;

	private const int kMaxRetryDelayInSeconds = 300;

	private const string kCatalogURL = "https://catalog.iap.cloud.unity3d.com";

	public static CloudCatalogImpl CreateInstance(string storeName)
	{
		return null;
	}

	internal CloudCatalogImpl(IAsyncWebUtil util, string cacheFile, ILogger logger, string catalogURL, string storeName)
	{
	}

	public void FetchProducts(Action<HashSet<ProductDefinition>> callback)
	{
	}

	internal void FetchProducts(Action<HashSet<ProductDefinition>> callback, int delayInSeconds)
	{
	}

	internal static HashSet<ProductDefinition> ParseProductsFromJSON(string json, string storeName)
	{
		return null;
	}

	internal static string CamelCaseToSnakeCase(string s)
	{
		return null;
	}

	private void TryPersistCatalog(string response)
	{
	}

	private HashSet<ProductDefinition> TryLoadCachedCatalog()
	{
		return null;
	}
}

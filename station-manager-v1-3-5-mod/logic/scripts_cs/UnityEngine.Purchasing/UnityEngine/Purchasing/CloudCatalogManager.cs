using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing;

internal class CloudCatalogManager
{
	private IAsyncUtil m_AsyncUtil;

	private string m_CacheFileName;

	private ILogger m_Logger;

	private string m_CatalogURL;

	private string m_StoreName;

	internal CloudCatalogManager(IAsyncUtil util, string cacheFile, ILogger logger, string catalogURL, string storeName)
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

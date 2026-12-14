using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing;

internal class StoreCatalogImpl
{
	private IAsyncWebUtil m_AsyncUtil;

	private string m_CatalogURL;

	private string m_StoreName;

	private FileReference m_cachedStoreCatalogReference;

	private static ILogger m_Logger;

	private static ProfileData profile;

	public static StoreCatalogImpl CreateInstance(string storeName, string baseUrl, ILogger logger)
	{
		return null;
	}

	internal StoreCatalogImpl(IAsyncWebUtil util, ILogger logger, string catalogURL, string storeName, FileReference fileReference)
	{
	}

	internal void FetchProducts(Action<List<ProductDefinition>> callback)
	{
	}

	internal static List<ProductDefinition> ParseProductsFromJSON(string json, string storeName)
	{
		return null;
	}
}

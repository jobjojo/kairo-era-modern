using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Scripting;

namespace UnityEngine.Purchasing;

public class Promo
{
	private static JSONStore s_PromoPurchaser;

	private static IStoreCallback s_Unity;

	private static RuntimePlatform s_RuntimePlatform;

	private static ILogger s_Logger;

	private static string s_Version;

	private static bool s_IsReady;

	private static string s_ProductJSON;

	[Preserve]
	public static bool IsReady()
	{
		return false;
	}

	[Preserve]
	public static string Version()
	{
		return null;
	}

	public static void InitPromo(RuntimePlatform platform, ILogger logger, string version)
	{
	}

	private static HashSet<Product> UpdatePromoProductList()
	{
		return null;
	}

	internal static void ProvideProductsToAds(JSONStore purchaser, IStoreCallback manager)
	{
	}

	private static void ProvideProductsToAds(HashSet<Product> productsForAds)
	{
	}

	[Preserve]
	public static string QueryPromoProducts()
	{
		return null;
	}

	[Preserve]
	public static bool InitiatePromoPurchase(string itemRequest)
	{
		return false;
	}

	[Preserve]
	public static bool InitiatePurchasingCommand(string command)
	{
		return false;
	}

	internal static bool OldPromoPurchase(string itemRequest)
	{
		return false;
	}
}

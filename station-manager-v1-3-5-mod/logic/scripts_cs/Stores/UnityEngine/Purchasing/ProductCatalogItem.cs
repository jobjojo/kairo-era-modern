using System;
using System.Collections.Generic;

namespace UnityEngine.Purchasing;

[Serializable]
public class ProductCatalogItem
{
	public string id;

	public ProductType type;

	[SerializeField]
	private List<StoreID> storeIDs;

	public LocalizedProductDescription defaultDescription;

	public int applePriceTier;

	public int xiaomiPriceTier;

	public Price googlePrice;

	[SerializeField]
	private List<LocalizedProductDescription> descriptions;

	[SerializeField]
	private List<ProductCatalogPayout> payouts;

	public ICollection<StoreID> allStoreIDs => null;

	public LocalizedProductDescription GetDescription(TranslationLocale locale)
	{
		return null;
	}
}

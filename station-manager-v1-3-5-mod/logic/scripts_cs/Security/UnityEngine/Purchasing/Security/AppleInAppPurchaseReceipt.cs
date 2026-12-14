using System;

namespace UnityEngine.Purchasing.Security;

public class AppleInAppPurchaseReceipt : IPurchaseReceipt
{
	internal int quantity { set; }

	public string productID { get; internal set; }

	public string transactionID { get; internal set; }

	internal string originalTransactionIdentifier { set; }

	internal DateTime purchaseDate { set; }

	internal DateTime originalPurchaseDate { set; }

	internal DateTime subscriptionExpirationDate { set; }

	internal DateTime cancellationDate { set; }
}

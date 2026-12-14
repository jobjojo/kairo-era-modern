namespace UnityEngine.Purchasing.Extension;

public class PurchaseFailureDescription
{
	public string productId { get; private set; }

	public PurchaseFailureReason reason { get; private set; }

	private string message { set; }

	public PurchaseFailureDescription(string productId, PurchaseFailureReason reason, string message)
	{
	}
}

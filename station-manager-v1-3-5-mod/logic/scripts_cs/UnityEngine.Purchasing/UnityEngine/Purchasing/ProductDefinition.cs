namespace UnityEngine.Purchasing;

public class ProductDefinition
{
	public string id { get; private set; }

	public string storeSpecificId { get; private set; }

	public ProductType type { get; private set; }

	public bool enabled { get; private set; }

	public ProductDefinition(string id, string storeSpecificId, ProductType type)
	{
	}

	public ProductDefinition(string id, string storeSpecificId, ProductType type, bool enabled)
	{
	}

	public ProductDefinition(string id, ProductType type)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

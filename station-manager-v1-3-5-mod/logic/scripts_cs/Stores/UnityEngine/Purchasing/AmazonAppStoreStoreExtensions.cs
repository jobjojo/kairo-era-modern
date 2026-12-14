using System.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing;

public class AmazonAppStoreStoreExtensions : IAmazonExtensions, IStoreExtension, IAmazonConfiguration, IStoreConfiguration
{
	private AndroidJavaObject android;

	public AmazonAppStoreStoreExtensions(AndroidJavaObject a)
	{
	}

	public void WriteSandboxJSON(HashSet<ProductDefinition> products)
	{
	}
}

using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Activation;

internal class ActivationServices
{
	private static IActivator _constructionActivator;

	private static IActivator ConstructionActivator => null;

	public static object CreateProxyFromAttributes(Type type, object[] activationAttributes)
	{
		return null;
	}

	public static ConstructionCall CreateConstructionCall(Type type, string activationUrl, object[] activationAttributes)
	{
		return null;
	}

	public static object AllocateUninitializedClassInstance(Type type)
	{
		return null;
	}

	public static void EnableProxyActivation(Type type, bool enable)
	{
	}
}

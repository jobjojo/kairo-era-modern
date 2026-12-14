namespace System.Runtime.Remoting.Proxies;

public abstract class RealProxy
{
	private Type class_to_proxy;

	private int _targetDomainId;

	internal string _targetUri;

	internal Identity _objectIdentity;

	private object _objTP;

	internal Identity ObjectIdentity => null;

	protected RealProxy(Type classToProxy)
	{
	}

	internal RealProxy(Type classToProxy, ClientIdentity identity)
	{
	}

	protected RealProxy(Type classToProxy, IntPtr stub, object stubData)
	{
	}

	private static Type InternalGetProxyType(object transparentProxy)
	{
		return null;
	}

	public Type GetProxiedType()
	{
		return null;
	}

	internal virtual object InternalGetTransparentProxy(string className)
	{
		return null;
	}

	public virtual object GetTransparentProxy()
	{
		return null;
	}

	internal void SetTargetDomain(int domainId)
	{
	}
}

namespace System.Runtime.Remoting.Activation;

internal class AppDomainLevelActivator : IActivator
{
	private string _activationUrl;

	private IActivator _next;

	public AppDomainLevelActivator(string activationUrl, IActivator next)
	{
	}
}

namespace System.Runtime.Remoting.Activation;

[Serializable]
internal class ContextLevelActivator : IActivator
{
	private IActivator m_NextActivator;

	public ContextLevelActivator(IActivator next)
	{
	}
}

namespace System.ComponentModel;

public class Component : MarshalByRefObject, IDisposable, IComponent
{
	private EventHandlerList event_handlers;

	private ISite mySite;

	private object disposedEvent;

	protected EventHandlerList Events => null;

	~Component()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool release_all)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

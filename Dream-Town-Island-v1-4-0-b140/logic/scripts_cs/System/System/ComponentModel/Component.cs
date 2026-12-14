using System.Runtime.InteropServices;

namespace System.ComponentModel;

[DesignerCategory("Component")]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.AutoDispatch)]
public class Component : MarshalByRefObject, IComponent, IDisposable
{
	private static readonly object EventDisposed;

	private ISite site;

	private EventHandlerList events;

	protected virtual bool CanRaiseEvents => false;

	internal bool CanRaiseEventsInternal => false;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual ISite Site => null;

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	protected bool DesignMode => false;

	~Component()
	{
	}

	public void Dispose()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	protected virtual object GetService(Type service)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}
}

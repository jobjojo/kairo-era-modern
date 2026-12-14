namespace System.ComponentModel;

public sealed class EventHandlerList : IDisposable
{
	private ListEntry entries;

	private Delegate null_entry;

	// C# has no syntax for parameterized property 'Item'.
	public Delegate get_Item(object key)
	{
		return null;
	}

	public void Dispose()
	{
	}

	private ListEntry FindEntry(object key)
	{
		return null;
	}
}

namespace System.ComponentModel;

public class RefreshEventArgs : EventArgs
{
	private readonly Type TypeChanged;

	public RefreshEventArgs(Type typeChanged)
	{
	}
}

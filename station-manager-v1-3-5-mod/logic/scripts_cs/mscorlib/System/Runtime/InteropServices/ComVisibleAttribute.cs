namespace System.Runtime.InteropServices;

public sealed class ComVisibleAttribute : Attribute
{
	private bool Visible;

	public ComVisibleAttribute(bool visibility)
	{
	}
}

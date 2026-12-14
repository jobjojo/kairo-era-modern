namespace System.Runtime.CompilerServices;

public sealed class InternalsVisibleToAttribute : Attribute
{
	private string assemblyName;

	private bool all_visible;

	public InternalsVisibleToAttribute(string assemblyName)
	{
	}
}

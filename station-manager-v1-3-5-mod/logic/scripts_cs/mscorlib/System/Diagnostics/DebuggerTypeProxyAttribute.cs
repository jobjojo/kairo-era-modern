namespace System.Diagnostics;

public sealed class DebuggerTypeProxyAttribute : Attribute
{
	private string proxy_type_name;

	public DebuggerTypeProxyAttribute(Type type)
	{
	}
}

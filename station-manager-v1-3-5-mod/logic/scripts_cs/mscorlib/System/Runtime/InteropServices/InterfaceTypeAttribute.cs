namespace System.Runtime.InteropServices;

public sealed class InterfaceTypeAttribute : Attribute
{
	private ComInterfaceType intType;

	public InterfaceTypeAttribute(ComInterfaceType interfaceType)
	{
	}
}

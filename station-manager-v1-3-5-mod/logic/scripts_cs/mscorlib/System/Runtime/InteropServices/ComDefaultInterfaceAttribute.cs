namespace System.Runtime.InteropServices;

public sealed class ComDefaultInterfaceAttribute : Attribute
{
	private Type _type;

	public ComDefaultInterfaceAttribute(Type defaultInterface)
	{
	}
}

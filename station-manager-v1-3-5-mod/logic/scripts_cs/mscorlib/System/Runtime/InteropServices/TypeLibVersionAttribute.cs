namespace System.Runtime.InteropServices;

public sealed class TypeLibVersionAttribute : Attribute
{
	private int major;

	private int minor;

	public TypeLibVersionAttribute(int major, int minor)
	{
	}
}

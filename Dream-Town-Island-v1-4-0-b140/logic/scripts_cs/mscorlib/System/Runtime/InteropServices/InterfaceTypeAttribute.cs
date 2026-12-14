namespace System.Runtime.InteropServices;

[ComVisible(true)]
[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
public sealed class InterfaceTypeAttribute : Attribute
{
	internal ComInterfaceType _val;

	public InterfaceTypeAttribute(ComInterfaceType interfaceType)
	{
	}
}

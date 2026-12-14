namespace System.Runtime.InteropServices;

public sealed class TypeLibImportClassAttribute : Attribute
{
	private string _importClass;

	public TypeLibImportClassAttribute(Type importClass)
	{
	}
}

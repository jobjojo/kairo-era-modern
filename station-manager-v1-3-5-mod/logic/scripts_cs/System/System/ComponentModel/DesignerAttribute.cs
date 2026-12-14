namespace System.ComponentModel;

public sealed class DesignerAttribute : Attribute
{
	private string name;

	private string basetypename;

	public string DesignerBaseTypeName => null;

	public string DesignerTypeName => null;

	public DesignerAttribute(string designerTypeName)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

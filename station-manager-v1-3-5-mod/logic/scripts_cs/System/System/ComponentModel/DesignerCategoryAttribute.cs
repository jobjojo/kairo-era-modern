namespace System.ComponentModel;

public sealed class DesignerCategoryAttribute : Attribute
{
	private string category;

	public static readonly DesignerCategoryAttribute Component;

	public static readonly DesignerCategoryAttribute Form;

	public static readonly DesignerCategoryAttribute Generic;

	public static readonly DesignerCategoryAttribute Default;

	public string Category => null;

	public DesignerCategoryAttribute(string category)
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

namespace System.ComponentModel;

public class CategoryAttribute : Attribute
{
	private string category;

	private bool IsLocalized;

	private static object lockobj;

	public string Category => null;

	public CategoryAttribute(string category)
	{
	}

	protected virtual string GetLocalizedString(string value)
	{
		return null;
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

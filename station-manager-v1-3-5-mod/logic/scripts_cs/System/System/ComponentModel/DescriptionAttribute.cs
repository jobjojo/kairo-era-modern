namespace System.ComponentModel;

public class DescriptionAttribute : Attribute
{
	private string desc;

	public static readonly DescriptionAttribute Default;

	public virtual string Description => null;

	protected string DescriptionValue => null;

	public DescriptionAttribute()
	{
	}

	public DescriptionAttribute(string name)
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

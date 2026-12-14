namespace System.ComponentModel;

public sealed class DesignerSerializationVisibilityAttribute : Attribute
{
	private DesignerSerializationVisibility visibility;

	public static readonly DesignerSerializationVisibilityAttribute Default;

	public static readonly DesignerSerializationVisibilityAttribute Content;

	public static readonly DesignerSerializationVisibilityAttribute Hidden;

	public static readonly DesignerSerializationVisibilityAttribute Visible;

	public DesignerSerializationVisibility Visibility => DesignerSerializationVisibility.Hidden;

	public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility vis)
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

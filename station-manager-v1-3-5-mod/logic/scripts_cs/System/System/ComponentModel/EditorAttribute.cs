namespace System.ComponentModel;

public sealed class EditorAttribute : Attribute
{
	private string name;

	private string basename;

	public string EditorBaseTypeName => null;

	public string EditorTypeName => null;

	public EditorAttribute(string typeName, string baseTypeName)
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

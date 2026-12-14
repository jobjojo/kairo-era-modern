namespace System.CodeDom.Compiler;

public sealed class GeneratedCodeAttribute : Attribute
{
	private string tool;

	private string version;

	public GeneratedCodeAttribute(string tool, string version)
	{
	}
}

namespace System.Runtime.CompilerServices;

[Serializable]
public class CompilationRelaxationsAttribute : Attribute
{
	private int relax;

	public CompilationRelaxationsAttribute(int relaxations)
	{
	}

	public CompilationRelaxationsAttribute(CompilationRelaxations relaxations)
	{
	}
}

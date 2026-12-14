namespace System.Reflection.Emit;

internal class ModuleBuilderTokenGenerator : TokenGenerator
{
	private ModuleBuilder mb;

	public ModuleBuilderTokenGenerator(ModuleBuilder mb)
	{
	}

	public int GetToken(MemberInfo member)
	{
		return 0;
	}
}

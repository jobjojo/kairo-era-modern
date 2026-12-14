using System.Runtime.InteropServices;

namespace System.Reflection.Emit;

public class ModuleBuilder : Module, _ModuleBuilder
{
	private int num_types;

	private TypeBuilder[] types;

	internal AssemblyBuilder assemblyb;

	private int[] table_indexes;

	private ModuleBuilderTokenGenerator token_gen;

	private static readonly char[] type_modifiers;

	internal int get_next_table_index(object obj, int table, bool inc)
	{
		return 0;
	}

	public override Type[] GetTypes()
	{
		return null;
	}

	private static int getToken(ModuleBuilder mb, object obj)
	{
		return 0;
	}

	internal int GetToken(MemberInfo member)
	{
		return 0;
	}

	internal void RegisterToken(object obj, int token)
	{
	}

	internal TokenGenerator GetTokenGenerator()
	{
		return null;
	}
}

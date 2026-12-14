using System.IO;
using System.Runtime.InteropServices;
using Mono.Security;

namespace System.Reflection.Emit;

public sealed class AssemblyBuilder : Assembly, _AssemblyBuilder
{
	private ModuleBuilder[] modules;

	private Module[] loaded_modules;

	internal Type corlib_object_type;

	internal Type corlib_value_type;

	internal Type corlib_enum_type;

	private StrongName sn;

	private readonly bool is_compiler_context;

	public override string Location => null;

	internal bool IsCompilerContext => false;

	public override Type[] GetExportedTypes()
	{
		return null;
	}

	internal override Module[] GetModulesInternal()
	{
		return null;
	}

	internal override Type[] GetTypes(bool exportedOnly)
	{
		return null;
	}

	public override ManifestResourceInfo GetManifestResourceInfo(string resourceName)
	{
		return null;
	}

	public override string[] GetManifestResourceNames()
	{
		return null;
	}

	public override Stream GetManifestResourceStream(string name)
	{
		return null;
	}

	private Exception not_supported()
	{
		return null;
	}

	internal override AssemblyName UnprotectedGetName()
	{
		return null;
	}
}

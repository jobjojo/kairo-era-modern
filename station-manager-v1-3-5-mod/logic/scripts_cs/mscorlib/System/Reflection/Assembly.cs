using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Policy;

namespace System.Reflection;

[Serializable]
public class Assembly : ICustomAttributeProvider, _Assembly
{
	internal class ResolveEventHolder
	{
		private ModuleResolveEventHandler ModuleResolve;
	}

	private class ResourceCloseHandler
	{
		private Module module;

		public ResourceCloseHandler(Module module)
		{
		}

		public void OnClose(object sender, EventArgs e)
		{
		}
	}

	private IntPtr _mono_assembly;

	private ResolveEventHolder resolve_event_holder;

	private Evidence _evidence;

	internal PermissionSet _minimum;

	internal PermissionSet _optional;

	internal PermissionSet _refuse;

	private PermissionSet _granted;

	private PermissionSet _denied;

	private bool fromByteArray;

	private string assemblyName;

	public virtual string FullName => null;

	public virtual string Location => null;

	internal Assembly()
	{
	}

	private string get_code_base(bool escaped)
	{
		return null;
	}

	private string get_fullname()
	{
		return null;
	}

	private string get_location()
	{
		return null;
	}

	private string GetCodeBase(bool escaped)
	{
		return null;
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	internal IntPtr GetManifestResourceInternal(string name, out int size, out Module module)
	{
		size = default;
		module = null;
		return (IntPtr)0;
	}

	public virtual Stream GetManifestResourceStream(string name)
	{
		return null;
	}

	internal virtual Type[] GetTypes(bool exportedOnly)
	{
		return null;
	}

	public virtual Type[] GetTypes()
	{
		return null;
	}

	public virtual Type[] GetExportedTypes()
	{
		return null;
	}

	public virtual Type GetType(string name, bool throwOnError)
	{
		return null;
	}

	public virtual Type GetType(string name)
	{
		return null;
	}

	internal Type InternalGetType(Module module, string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	public Type GetType(string name, bool throwOnError, bool ignoreCase)
	{
		return null;
	}

	private static void FillName(Assembly ass, AssemblyName aname)
	{
	}

	[MonoTODO]
	public virtual AssemblyName GetName(bool copiedName)
	{
		return null;
	}

	public virtual AssemblyName GetName()
	{
		return null;
	}

	internal virtual AssemblyName UnprotectedGetName()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public static Assembly GetAssembly(Type type)
	{
		return null;
	}

	public static Assembly Load(string assemblyString)
	{
		return null;
	}

	public Module GetModule(string name)
	{
		return null;
	}

	internal virtual Module[] GetModulesInternal()
	{
		return null;
	}

	public Module[] GetModules(bool getResourceModules)
	{
		return null;
	}

	public virtual string[] GetManifestResourceNames()
	{
		return null;
	}

	public static Assembly GetExecutingAssembly()
	{
		return null;
	}

	private bool GetManifestResourceInfoInternal(string name, ManifestResourceInfo info)
	{
		return false;
	}

	public virtual ManifestResourceInfo GetManifestResourceInfo(string resourceName)
	{
		return null;
	}
}

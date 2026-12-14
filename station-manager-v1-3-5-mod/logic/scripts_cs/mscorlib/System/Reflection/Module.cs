using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection;

[Serializable]
public class Module : ISerializable, ICustomAttributeProvider, _Module
{
	private const BindingFlags defaultBindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;

	public static readonly TypeFilter FilterTypeName;

	public static readonly TypeFilter FilterTypeNameIgnoreCase;

	private IntPtr _impl;

	internal Assembly assembly;

	internal string fqname;

	internal string name;

	internal string scopename;

	internal bool is_resource;

	internal int token;

	public Assembly Assembly => null;

	public string ScopeName => null;

	internal Module()
	{
	}

	static Module()
	{
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	private Type[] InternalGetTypes()
	{
		return null;
	}

	public virtual Type[] GetTypes()
	{
		return null;
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	public bool IsResource()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	private static bool filter_by_type_name(Type m, object filterCriteria)
	{
		return false;
	}

	private static bool filter_by_type_name_ignore_case(Type m, object filterCriteria)
	{
		return false;
	}
}

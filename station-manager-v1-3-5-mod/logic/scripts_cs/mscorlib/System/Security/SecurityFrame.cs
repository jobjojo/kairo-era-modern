using System.Collections;
using System.Reflection;

namespace System.Security;

internal struct SecurityFrame
{
	private AppDomain _domain = null;

	private MethodInfo _method = null;

	private PermissionSet _assert = null;

	private PermissionSet _deny = null;

	private PermissionSet _permitonly = null;

	public Assembly Assembly => null;

	public AppDomain Domain => null;

	internal SecurityFrame(RuntimeSecurityFrame frame)
	{
	}

	private static Array _GetSecurityStack(int skip)
	{
		return null;
	}

	internal void InitFromRuntimeFrame(RuntimeSecurityFrame frame)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public static ArrayList GetStack(int skipFrames)
	{
		return null;
	}
}

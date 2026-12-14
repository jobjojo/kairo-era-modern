using System.Collections;
using System.Security.Permissions;

namespace System.Security;

public static class SecurityManager
{
	private static object _lockObject;

	private static Hashtable _declsecCache;

	private static SecurityPermission _execution;

	[Obsolete]
	public static bool SecurityEnabled => false;

	static SecurityManager()
	{
	}

	internal static PermissionSet Decode(IntPtr permissions, int length)
	{
		return null;
	}

	internal static PermissionSet Decode(byte[] encodedPermissions)
	{
		return null;
	}
}

using System.Security.Permissions;
using System.Security.Policy;

namespace System.Security;

[Serializable]
public class PermissionSet
{
	private PolicyLevel Resolver;

	internal bool DeclarativeSecurity { set; }

	public PermissionSet()
	{
	}

	internal PermissionSet(string xml)
	{
	}

	public PermissionSet(PermissionState state)
	{
	}

	internal void SetReadOnly(bool value)
	{
	}

	internal static PermissionSet CreateFromBinaryFormat(byte[] data)
	{
		return null;
	}
}

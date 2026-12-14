namespace System.Security.Permissions;

[Serializable]
public sealed class SecurityPermission : CodeAccessPermission, IBuiltInPermission, IUnrestrictedPermission
{
	private SecurityPermissionFlag flags;

	public SecurityPermissionFlag Flags
	{
		set
		{
		}
	}

	public SecurityPermission(SecurityPermissionFlag flag)
	{
	}

	public bool IsUnrestricted()
	{
		return false;
	}

	public override bool IsSubsetOf(IPermission target)
	{
		return false;
	}

	public override SecurityElement ToXml()
	{
		return null;
	}

	private bool IsEmpty()
	{
		return false;
	}

	private SecurityPermission Cast(IPermission target)
	{
		return null;
	}
}

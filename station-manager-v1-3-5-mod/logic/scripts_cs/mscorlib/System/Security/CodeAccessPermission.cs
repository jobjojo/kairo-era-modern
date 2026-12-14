namespace System.Security;

[Serializable]
[MonoTODO]
public abstract class CodeAccessPermission : IPermission, ISecurityEncodable, IStackWalk
{
	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public abstract bool IsSubsetOf(IPermission target);

	public override string ToString()
	{
		return null;
	}

	public abstract SecurityElement ToXml();

	internal SecurityElement Element(int version)
	{
		return null;
	}

	internal static void ThrowInvalidPermission(IPermission target, Type expected)
	{
	}
}

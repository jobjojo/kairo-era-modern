namespace System.Security.Policy;

[Serializable]
public sealed class PolicyStatement : ISecurityEncodable, ISecurityPolicyEncodable
{
	private PermissionSet perms;

	private PolicyStatementAttribute attrs;

	public PermissionSet PermissionSet => null;

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

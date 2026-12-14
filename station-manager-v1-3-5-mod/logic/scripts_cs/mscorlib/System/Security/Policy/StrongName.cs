using System.Security.Permissions;

namespace System.Security.Policy;

[Serializable]
public sealed class StrongName : IBuiltInEvidence, IIdentityPermissionFactory
{
	private StrongNamePublicKeyBlob publickey;

	private string name;

	private Version version;

	public string Name => null;

	public StrongNamePublicKeyBlob PublicKey => null;

	public Version Version => null;

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}

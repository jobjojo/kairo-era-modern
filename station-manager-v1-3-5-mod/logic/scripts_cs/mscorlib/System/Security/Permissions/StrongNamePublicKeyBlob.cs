namespace System.Security.Permissions;

[Serializable]
public sealed class StrongNamePublicKeyBlob
{
	internal byte[] pubkey;

	public override bool Equals(object obj)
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

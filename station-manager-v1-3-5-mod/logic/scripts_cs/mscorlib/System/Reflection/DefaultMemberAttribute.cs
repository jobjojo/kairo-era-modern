namespace System.Reflection;

[Serializable]
public sealed class DefaultMemberAttribute : Attribute
{
	private string member_name;

	public string MemberName => null;

	public DefaultMemberAttribute(string memberName)
	{
	}
}

using System.Collections;

namespace System.Security.Policy;

[Serializable]
public abstract class CodeGroup
{
	private PolicyStatement m_policy;

	private IMembershipCondition m_membershipCondition;

	private string m_description;

	private string m_name;

	private ArrayList m_children;

	public string Description => null;

	public IMembershipCondition MembershipCondition => null;

	public string Name => null;

	public IList Children => null;

	public override bool Equals(object o)
	{
		return false;
	}

	public bool Equals(CodeGroup cg, bool compareChildren)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

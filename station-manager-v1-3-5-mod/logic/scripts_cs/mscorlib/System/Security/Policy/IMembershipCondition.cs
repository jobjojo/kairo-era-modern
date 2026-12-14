namespace System.Security.Policy;

public interface IMembershipCondition : ISecurityEncodable, ISecurityPolicyEncodable
{
	new bool Equals(object obj);
}

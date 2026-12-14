using System.Collections;

namespace System.Security.Policy;

[Serializable]
public sealed class PolicyLevel
{
	private string label;

	private CodeGroup root_code_group;

	private ArrayList full_trust_assemblies;

	private ArrayList named_permission_sets;

	private string _location;

	private PolicyLevelType _type;

	private Hashtable fullNames;

	private SecurityElement xml;
}

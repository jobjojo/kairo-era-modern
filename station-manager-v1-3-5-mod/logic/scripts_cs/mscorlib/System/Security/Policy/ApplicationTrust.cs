using System.Collections.Generic;

namespace System.Security.Policy;

[Serializable]
public sealed class ApplicationTrust : ISecurityEncodable
{
	private IList<StrongName> fullTrustAssemblies;
}

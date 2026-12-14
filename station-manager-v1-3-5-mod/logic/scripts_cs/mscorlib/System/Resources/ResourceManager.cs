using System.Collections;

namespace System.Resources;

[Serializable]
public class ResourceManager
{
	private static Hashtable ResourceCache;

	private static Hashtable NonExistent;

	public static readonly int HeaderVersionNumber;

	public static readonly int MagicNumber;

	private Type resourceSetType;

	protected ResourceManager()
	{
	}
}

namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class DefaultDependencyAttribute : Attribute
{
	private LoadHint hint;

	public DefaultDependencyAttribute(LoadHint loadHintArgument)
	{
	}
}

namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class RuntimeCompatibilityAttribute : Attribute
{
	private bool wrap_non_exception_throws;

	public bool WrapNonExceptionThrows
	{
		set
		{
		}
	}
}

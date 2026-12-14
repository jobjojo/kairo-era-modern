namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false)]
internal sealed class NotNullWhenAttribute : Attribute
{
	private readonly bool ReturnValue;

	public NotNullWhenAttribute(bool returnValue)
	{
	}
}

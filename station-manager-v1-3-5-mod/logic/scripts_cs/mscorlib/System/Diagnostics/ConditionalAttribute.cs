namespace System.Diagnostics;

[Serializable]
public sealed class ConditionalAttribute : Attribute
{
	private string myCondition;

	public ConditionalAttribute(string conditionString)
	{
	}
}

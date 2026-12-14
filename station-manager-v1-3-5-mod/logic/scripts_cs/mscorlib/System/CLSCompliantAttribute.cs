namespace System;

[Serializable]
public sealed class CLSCompliantAttribute : Attribute
{
	private bool is_compliant;

	public CLSCompliantAttribute(bool isCompliant)
	{
	}
}

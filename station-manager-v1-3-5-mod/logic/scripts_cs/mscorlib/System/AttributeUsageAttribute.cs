namespace System;

[Serializable]
public sealed class AttributeUsageAttribute : Attribute
{
	private AttributeTargets valid_on;

	private bool allow_multiple;

	private bool inherited;

	public bool AllowMultiple
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool Inherited
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public AttributeUsageAttribute(AttributeTargets validOn)
	{
	}
}

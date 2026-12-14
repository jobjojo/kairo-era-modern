namespace System.ComponentModel;

[Obsolete]
public class RecommendedAsConfigurableAttribute : Attribute
{
	private bool recommendedAsConfigurable;

	public static readonly RecommendedAsConfigurableAttribute Default;

	public static readonly RecommendedAsConfigurableAttribute No;

	public static readonly RecommendedAsConfigurableAttribute Yes;

	public bool RecommendedAsConfigurable => false;

	public RecommendedAsConfigurableAttribute(bool recommendedAsConfigurable)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

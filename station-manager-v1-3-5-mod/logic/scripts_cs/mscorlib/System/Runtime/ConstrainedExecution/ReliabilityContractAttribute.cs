namespace System.Runtime.ConstrainedExecution;

public sealed class ReliabilityContractAttribute : Attribute
{
	private Consistency consistency;

	private Cer cer;

	public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
	{
	}
}

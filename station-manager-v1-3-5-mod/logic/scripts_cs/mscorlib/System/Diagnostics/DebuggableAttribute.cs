namespace System.Diagnostics;

public sealed class DebuggableAttribute : Attribute
{
	[Flags]
	public enum DebuggingModes
	{
		None = 0,
		Default = 1,
		IgnoreSymbolStoreSequencePoints = 2,
		EnableEditAndContinue = 4,
		DisableOptimizations = 0x100
	}

	private bool JITTrackingEnabledFlag;

	private bool JITOptimizerDisabledFlag;

	private DebuggingModes debuggingModes;

	public DebuggableAttribute(DebuggingModes modes)
	{
	}
}

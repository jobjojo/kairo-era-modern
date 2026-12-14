namespace System.Text;

public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer
{
	private string replacement;

	private int current;

	private bool fallback_assigned;

	public override int Remaining => 0;

	public EncoderReplacementFallbackBuffer(EncoderReplacementFallback fallback)
	{
	}

	public override bool Fallback(char charUnknown, int index)
	{
		return false;
	}

	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
	{
		return false;
	}

	private bool Fallback(int index)
	{
		return false;
	}

	public override char GetNextChar()
	{
		return '\0';
	}
}

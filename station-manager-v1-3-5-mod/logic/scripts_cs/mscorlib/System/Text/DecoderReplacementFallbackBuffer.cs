namespace System.Text;

public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
{
	private bool fallback_assigned;

	private int current;

	private string replacement;

	public override int Remaining => 0;

	public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback)
	{
	}

	public override bool Fallback(byte[] bytesUnknown, int index)
	{
		return false;
	}

	public override char GetNextChar()
	{
		return '\0';
	}

	public override void Reset()
	{
	}
}

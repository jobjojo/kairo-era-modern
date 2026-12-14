namespace System.Text;

[Serializable]
public abstract class Decoder
{
	private DecoderFallback fallback;

	private DecoderFallbackBuffer fallback_buffer;

	public DecoderFallback Fallback
	{
		set
		{
		}
	}

	public DecoderFallbackBuffer FallbackBuffer => null;

	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);
}

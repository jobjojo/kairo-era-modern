namespace System.Text;

[Serializable]
public abstract class DecoderFallback
{
	private static DecoderFallback exception_fallback;

	private static DecoderFallback replacement_fallback;

	private static DecoderFallback standard_safe_fallback;

	public static DecoderFallback ExceptionFallback => null;

	public static DecoderFallback ReplacementFallback => null;

	internal static DecoderFallback StandardSafeFallback => null;

	public abstract DecoderFallbackBuffer CreateFallbackBuffer();
}

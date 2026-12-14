namespace System.Text;

[Serializable]
public abstract class EncoderFallback
{
	private static EncoderFallback exception_fallback;

	private static EncoderFallback replacement_fallback;

	private static EncoderFallback standard_safe_fallback;

	public static EncoderFallback ExceptionFallback => null;

	public static EncoderFallback ReplacementFallback => null;

	internal static EncoderFallback StandardSafeFallback => null;

	public abstract EncoderFallbackBuffer CreateFallbackBuffer();
}

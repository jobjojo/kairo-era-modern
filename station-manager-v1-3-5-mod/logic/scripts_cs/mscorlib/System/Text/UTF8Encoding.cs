namespace System.Text;

[Serializable]
[MonoTODO]
[MonoTODO]
public class UTF8Encoding : Encoding
{
	[Serializable]
	private class UTF8Decoder : Decoder
	{
		private uint leftOverBits;

		private uint leftOverCount;

		public UTF8Decoder(DecoderFallback fallback)
		{
		}

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}
	}

	private bool emitIdentifier;

	public UTF8Encoding()
	{
	}

	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier)
	{
	}

	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes)
	{
	}

	private static int InternalGetByteCount(char[] chars, int index, int count, ref char leftOver, bool flush)
	{
		return 0;
	}

	private unsafe static int InternalGetByteCount(char* chars, int count, ref char leftOver, bool flush)
	{
		return 0;
	}

	public override int GetByteCount(char[] chars, int index, int count)
	{
		return 0;
	}

	public unsafe override int GetByteCount(char* chars, int count)
	{
		return 0;
	}

	private static int InternalGetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, ref char leftOver, bool flush)
	{
		return 0;
	}

	private unsafe static int InternalGetBytes(char* chars, int count, byte* bytes, int bcount, ref char leftOver, bool flush)
	{
		return 0;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
	{
		return 0;
	}

	private static int InternalGetCharCount(byte[] bytes, int index, int count, uint leftOverBits, uint leftOverCount, object provider, ref DecoderFallbackBuffer fallbackBuffer, ref byte[] bufferArg, bool flush)
	{
		return 0;
	}

	private unsafe static int InternalGetCharCount(byte* bytes, int count, uint leftOverBits, uint leftOverCount, object provider, ref DecoderFallbackBuffer fallbackBuffer, ref byte[] bufferArg, bool flush)
	{
		return 0;
	}

	private unsafe static int Fallback(object provider, ref DecoderFallbackBuffer buffer, ref byte[] bufferArg, byte* bytes, long index, uint size)
	{
		return 0;
	}

	private unsafe static void Fallback(object provider, ref DecoderFallbackBuffer buffer, ref byte[] bufferArg, byte* bytes, long byteIndex, uint size, char* chars, ref int charIndex)
	{
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		return 0;
	}

	private static int InternalGetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, ref uint leftOverBits, ref uint leftOverCount, object provider, ref DecoderFallbackBuffer fallbackBuffer, ref byte[] bufferArg, bool flush)
	{
		return 0;
	}

	private unsafe static int InternalGetChars(byte* bytes, int byteCount, char* chars, int charCount, ref uint leftOverBits, ref uint leftOverCount, object provider, ref DecoderFallbackBuffer fallbackBuffer, ref byte[] bufferArg, bool flush)
	{
		return 0;
	}

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
	{
		return 0;
	}

	public override int GetMaxByteCount(int charCount)
	{
		return 0;
	}

	public override int GetMaxCharCount(int byteCount)
	{
		return 0;
	}

	public override Decoder GetDecoder()
	{
		return null;
	}

	public override byte[] GetPreamble()
	{
		return null;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override int GetByteCount(string chars)
	{
		return 0;
	}

	public override string GetString(byte[] bytes, int index, int count)
	{
		return null;
	}
}

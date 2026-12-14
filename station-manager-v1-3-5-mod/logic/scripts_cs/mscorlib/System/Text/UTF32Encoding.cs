namespace System.Text;

[Serializable]
public sealed class UTF32Encoding : Encoding
{
	private sealed class UTF32Decoder : Decoder
	{
		private bool bigEndian;

		private int leftOverByte;

		private int leftOverLength;

		public UTF32Decoder(bool bigEndian)
		{
		}

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}
	}

	private bool bigEndian;

	private bool byteOrderMark;

	public UTF32Encoding()
	{
	}

	public UTF32Encoding(bool bigEndian, bool byteOrderMark)
	{
	}

	public UTF32Encoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidCharacters)
	{
	}

	[MonoTODO]
	public override int GetByteCount(char[] chars, int index, int count)
	{
		return 0;
	}

	[MonoTODO]
	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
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

	public unsafe override int GetByteCount(char* chars, int count)
	{
		return 0;
	}

	public override int GetByteCount(string s)
	{
		return 0;
	}

	public unsafe override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
	{
		return 0;
	}

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	public override string GetString(byte[] bytes, int index, int count)
	{
		return null;
	}
}

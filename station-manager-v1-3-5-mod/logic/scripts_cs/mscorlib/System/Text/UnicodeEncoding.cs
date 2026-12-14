namespace System.Text;

[Serializable]
[MonoTODO]
public class UnicodeEncoding : Encoding
{
	private sealed class UnicodeDecoder : Decoder
	{
		private bool bigEndian;

		private int leftOverByte;

		public UnicodeDecoder(bool bigEndian)
		{
		}

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}
	}

	private bool bigEndian;

	private bool byteOrderMark;

	public UnicodeEncoding()
	{
	}

	public UnicodeEncoding(bool bigEndian, bool byteOrderMark)
	{
	}

	public UnicodeEncoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidBytes)
	{
	}

	public override int GetByteCount(char[] chars, int index, int count)
	{
		return 0;
	}

	public override int GetByteCount(string s)
	{
		return 0;
	}

	public unsafe override int GetByteCount(char* chars, int count)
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

	private unsafe int GetBytesInternal(char* chars, int charCount, byte* bytes, int byteCount)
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

	public override string GetString(byte[] bytes, int index, int count)
	{
		return null;
	}

	private unsafe int GetCharsInternal(byte* bytes, int byteCount, char* chars, int charCount)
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

	private unsafe static void CopyChars(byte* src, byte* dest, int count, bool bigEndian)
	{
	}
}

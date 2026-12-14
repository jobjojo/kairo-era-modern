namespace System.Text;

[Serializable]
[MonoTODO]
public class UTF7Encoding : Encoding
{
	private sealed class UTF7Decoder : Decoder
	{
		private int leftOver;

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}
	}

	private bool allowOptionals;

	private static readonly byte[] encodingRules;

	private static readonly sbyte[] base64Values;

	public UTF7Encoding()
	{
	}

	public UTF7Encoding(bool allowOptionals)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	private static int InternalGetByteCount(char[] chars, int index, int count, bool flush, int leftOver, bool isInShifted, bool allowOptionals)
	{
		return 0;
	}

	public override int GetByteCount(char[] chars, int index, int count)
	{
		return 0;
	}

	private static int InternalGetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush, ref int leftOver, ref bool isInShifted, bool allowOptionals)
	{
		return 0;
	}

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	private static int InternalGetCharCount(byte[] bytes, int index, int count, int leftOver)
	{
		return 0;
	}

	public override int GetCharCount(byte[] bytes, int index, int count)
	{
		return 0;
	}

	private static int InternalGetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, ref int leftOver)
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

using System.Reflection;

namespace System.Text;

[Serializable]
public abstract class Encoding : ICloneable
{
	private sealed class ForwardingDecoder : Decoder
	{
		private Encoding encoding;

		public ForwardingDecoder(Encoding enc)
		{
		}

		public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
		{
			return 0;
		}
	}

	internal int codePage;

	internal int windows_code_page;

	private bool is_readonly;

	private DecoderFallback decoder_fallback;

	private EncoderFallback encoder_fallback;

	private static Assembly i18nAssembly;

	private static bool i18nDisabled;

	private static readonly object[] encodings;

	internal string body_name;

	internal string encoding_name;

	internal string header_name;

	internal bool is_mail_news_display;

	internal bool is_mail_news_save;

	internal bool is_browser_save;

	internal bool is_browser_display;

	internal string web_name;

	private static Encoding asciiEncoding;

	private static Encoding bigEndianEncoding;

	private static Encoding defaultEncoding;

	private static Encoding utf7Encoding;

	private static Encoding utf8EncodingWithMarkers;

	private static Encoding utf8EncodingWithoutMarkers;

	private static Encoding unicodeEncoding;

	private static Encoding isoLatin1Encoding;

	private static Encoding utf8EncodingUnsafe;

	private static Encoding utf32Encoding;

	private static Encoding bigEndianUTF32Encoding;

	private static readonly object lockobj;

	public bool IsReadOnly => false;

	public DecoderFallback DecoderFallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public EncoderFallback EncoderFallback => null;

	public virtual string HeaderName => null;

	public virtual string WebName => null;

	public static Encoding ASCII => null;

	public static Encoding BigEndianUnicode => null;

	public static Encoding Default => null;

	private static Encoding ISOLatin1 => null;

	public static Encoding UTF7 => null;

	public static Encoding UTF8 => null;

	internal static Encoding UTF8Unmarked => null;

	internal static Encoding UTF8UnmarkedUnsafe => null;

	public static Encoding Unicode => null;

	public static Encoding UTF32 => null;

	internal static Encoding BigEndianUTF32 => null;

	protected Encoding()
	{
	}

	protected Encoding(int codePage)
	{
	}

	internal static string _(string arg)
	{
		return null;
	}

	internal void SetFallbackInternal(EncoderFallback e, DecoderFallback d)
	{
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public abstract int GetByteCount(char[] chars, int index, int count);

	public virtual int GetByteCount(string s)
	{
		return 0;
	}

	public virtual int GetByteCount(char[] chars)
	{
		return 0;
	}

	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex);

	public virtual int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex)
	{
		return 0;
	}

	public virtual byte[] GetBytes(string s)
	{
		return null;
	}

	public virtual byte[] GetBytes(char[] chars, int index, int count)
	{
		return null;
	}

	public virtual byte[] GetBytes(char[] chars)
	{
		return null;
	}

	public abstract int GetCharCount(byte[] bytes, int index, int count);

	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex);

	public virtual char[] GetChars(byte[] bytes, int index, int count)
	{
		return null;
	}

	public virtual Decoder GetDecoder()
	{
		return null;
	}

	private static object InvokeI18N(string name, params object[] args)
	{
		return null;
	}

	public static Encoding GetEncoding(int codepage)
	{
		return null;
	}

	public virtual object Clone()
	{
		return null;
	}

	public static Encoding GetEncoding(string name)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public abstract int GetMaxByteCount(int charCount);

	public abstract int GetMaxCharCount(int byteCount);

	public virtual byte[] GetPreamble()
	{
		return null;
	}

	public virtual string GetString(byte[] bytes, int index, int count)
	{
		return null;
	}

	public virtual string GetString(byte[] bytes)
	{
		return null;
	}

	internal static string InternalCodePage(ref int code_page)
	{
		return null;
	}

	public unsafe virtual int GetByteCount(char* chars, int count)
	{
		return 0;
	}

	public unsafe virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount)
	{
		return 0;
	}
}

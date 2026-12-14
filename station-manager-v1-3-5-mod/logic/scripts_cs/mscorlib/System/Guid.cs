using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace System;

[Serializable]
[StructLayout((LayoutKind)0, Size = 16)]
public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid>
{
	internal class GuidParser
	{
		private string _src;

		private int _length;

		private int _cur;

		public GuidParser(string src)
		{
		}

		private void Reset()
		{
		}

		private bool AtEnd()
		{
			return false;
		}

		private void ThrowFormatException()
		{
		}

		private ulong ParseHex(int length, bool strictLength)
		{
			return 0uL;
		}

		private bool ParseOptChar(char c)
		{
			return false;
		}

		private void ParseChar(char c)
		{
		}

		private Guid ParseGuid1()
		{
			return default;
		}

		private void ParseHexPrefix()
		{
		}

		private Guid ParseGuid2()
		{
			return default;
		}

		public Guid Parse()
		{
			return default;
		}
	}

	private int _a = 0;

	private short _b = 0;

	private short _c = 0;

	private byte _d = 0;

	private byte _e = 0;

	private byte _f = 0;

	private byte _g = 0;

	private byte _h = 0;

	private byte _i = 0;

	private byte _j = 0;

	private byte _k = 0;

	public static readonly Guid Empty;

	private static object _rngAccess;

	private static RandomNumberGenerator _rng;

	public Guid(byte[] b)
	{
	}

	public Guid(string g)
	{
	}

	public Guid(int a, short b, short c, byte[] d)
	{
	}

	public Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k)
	{
	}

	static Guid()
	{
	}

	private static void CheckNull(object o)
	{
	}

	private static void CheckLength(byte[] o, int l)
	{
	}

	private static void CheckArray(byte[] o, int l)
	{
	}

	private static int Compare(int x, int y)
	{
		return 0;
	}

	public int CompareTo(object value)
	{
		return 0;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public int CompareTo(Guid value)
	{
		return 0;
	}

	public bool Equals(Guid g)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static char ToHex(int b)
	{
		return '\0';
	}

	public static Guid NewGuid()
	{
		return default;
	}

	private static void AppendInt(StringBuilder builder, int value)
	{
	}

	private static void AppendShort(StringBuilder builder, short value)
	{
	}

	private static void AppendByte(StringBuilder builder, byte value)
	{
	}

	private string BaseToString(bool h, bool p, bool b)
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider provider)
	{
		return null;
	}

	public static bool operator ==(Guid a, Guid b)
	{
		return false;
	}
}

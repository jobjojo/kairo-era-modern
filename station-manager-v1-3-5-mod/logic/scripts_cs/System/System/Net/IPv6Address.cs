namespace System.Net;

[Serializable]
internal class IPv6Address
{
	private ushort[] address;

	private int prefixLength;

	private long scopeId;

	public static readonly IPv6Address Loopback;

	public static readonly IPv6Address Unspecified;

	public ushort[] Address => null;

	public long ScopeId
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public IPv6Address(ushort[] addr)
	{
	}

	public IPv6Address(ushort[] addr, int prefixLength)
	{
	}

	public IPv6Address(ushort[] addr, int prefixLength, int scopeId)
	{
	}

	public static IPv6Address Parse(string ipString)
	{
		return null;
	}

	private static int Fill(ushort[] addr, string ipString)
	{
		return 0;
	}

	private static bool TryParse(string prefix, out int res)
	{
		res = default;
		return false;
	}

	public static bool TryParse(string ipString, out IPv6Address result)
	{
		result = null;
		return false;
	}

	public static bool IsLoopback(IPv6Address addr)
	{
		return false;
	}

	private static ushort SwapUShort(ushort number)
	{
		return 0;
	}

	private int AsIPv4Int()
	{
		return 0;
	}

	public bool IsIPv4Compatible()
	{
		return false;
	}

	public bool IsIPv4Mapped()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(bool fullLength)
	{
		return null;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private static int Hash(int i, int j, int k, int l)
	{
		return 0;
	}
}

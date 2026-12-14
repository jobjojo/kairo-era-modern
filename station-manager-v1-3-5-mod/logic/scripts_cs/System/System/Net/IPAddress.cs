using System.Net.Sockets;

namespace System.Net;

[Serializable]
public class IPAddress
{
	private long m_Address;

	private AddressFamily m_Family;

	private ushort[] m_Numbers;

	private long m_ScopeId;

	public static readonly IPAddress Any;

	public static readonly IPAddress Broadcast;

	public static readonly IPAddress Loopback;

	public static readonly IPAddress None;

	public static readonly IPAddress IPv6Any;

	public static readonly IPAddress IPv6Loopback;

	public static readonly IPAddress IPv6None;

	private int m_HashCode;

	internal long InternalIPv4Address => 0L;

	public long ScopeId => 0L;

	public AddressFamily AddressFamily => AddressFamily.Unspecified;

	public IPAddress(long addr)
	{
	}

	internal IPAddress(ushort[] address, long scopeId)
	{
	}

	private static short SwapShort(short number)
	{
		return 0;
	}

	private static int SwapInt(int number)
	{
		return 0;
	}

	private static long SwapLong(long number)
	{
		return 0L;
	}

	public static short HostToNetworkOrder(short host)
	{
		return 0;
	}

	public static int HostToNetworkOrder(int host)
	{
		return 0;
	}

	public static long HostToNetworkOrder(long host)
	{
		return 0L;
	}

	public static short NetworkToHostOrder(short network)
	{
		return 0;
	}

	public static int NetworkToHostOrder(int network)
	{
		return 0;
	}

	public static long NetworkToHostOrder(long network)
	{
		return 0L;
	}

	public static IPAddress Parse(string ipString)
	{
		return null;
	}

	public static bool TryParse(string ipString, out IPAddress address)
	{
		address = null;
		return false;
	}

	private static IPAddress ParseIPV4(string ip)
	{
		return null;
	}

	private static IPAddress ParseIPV6(string ip)
	{
		return null;
	}

	public static bool IsLoopback(IPAddress addr)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	private static string ToString(long addr)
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

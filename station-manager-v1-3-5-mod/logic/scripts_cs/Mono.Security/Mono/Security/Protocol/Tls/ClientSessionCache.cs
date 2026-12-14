using System.Collections;

namespace Mono.Security.Protocol.Tls;

internal class ClientSessionCache
{
	private static Hashtable cache;

	private static object locker;

	static ClientSessionCache()
	{
	}

	public static void Add(string host, byte[] id)
	{
	}

	public static byte[] FromHost(string host)
	{
		return null;
	}

	private static ClientSessionInfo FromContext(Context context, bool checkValidity)
	{
		return null;
	}

	public static bool SetContextInCache(Context context)
	{
		return false;
	}

	public static bool SetContextFromCache(Context context)
	{
		return false;
	}
}

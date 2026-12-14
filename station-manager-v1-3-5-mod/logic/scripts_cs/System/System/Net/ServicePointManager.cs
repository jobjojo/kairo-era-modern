using System.Collections.Specialized;
using System.Net.Security;

namespace System.Net;

public class ServicePointManager
{
	private class SPKey
	{
		private Uri uri;

		private bool use_connect;

		public SPKey(Uri uri, bool use_connect)
		{
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object obj)
		{
			return false;
		}
	}

	private static HybridDictionary servicePoints;

	private static ICertificatePolicy policy;

	private static int defaultConnectionLimit;

	private static int maxServicePointIdleTime;

	private static int maxServicePoints;

	private static bool _checkCRL;

	private static SecurityProtocolType _securityProtocol;

	private static bool expectContinue;

	private static bool useNagle;

	private static RemoteCertificateValidationCallback server_cert_cb;

	[Obsolete]
	public static ICertificatePolicy CertificatePolicy => null;

	[System.MonoTODO]
	public static bool CheckCertificateRevocationList => false;

	public static SecurityProtocolType SecurityProtocol => (SecurityProtocolType)0;

	public static RemoteCertificateValidationCallback ServerCertificateValidationCallback => null;

	static ServicePointManager()
	{
	}

	public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
	{
		return null;
	}

	internal static void RecycleServicePoints()
	{
	}
}

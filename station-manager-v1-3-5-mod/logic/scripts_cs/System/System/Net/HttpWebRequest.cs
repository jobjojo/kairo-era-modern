using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace System.Net;

[Serializable]
public class HttpWebRequest : WebRequest, ISerializable
{
	private Uri requestUri;

	private Uri actualUri;

	private bool hostChanged;

	private bool allowAutoRedirect;

	private bool allowBuffering;

	private X509CertificateCollection certificates;

	private string connectionGroup;

	private long contentLength;

	private WebHeaderCollection webHeaders;

	private bool keepAlive;

	private int maxAutoRedirect;

	private string mediaType;

	private string method;

	private string initialMethod;

	private bool pipelined;

	private Version version;

	private IWebProxy proxy;

	private bool sendChunked;

	private ServicePoint servicePoint;

	private int timeout;

	private int redirects;

	private object locker;

	private static int defaultMaxResponseHeadersLength;

	private int readWriteTimeout;

	public Uri Address => null;

	public ServicePoint ServicePoint => null;

	public HttpWebRequest(Uri uri)
	{
	}

	[Obsolete]
	protected HttpWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	static HttpWebRequest()
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	internal ServicePoint GetServicePoint()
	{
		return null;
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}

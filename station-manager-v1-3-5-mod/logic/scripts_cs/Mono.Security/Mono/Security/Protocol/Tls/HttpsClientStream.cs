using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Mono.Security.Protocol.Tls;

internal class HttpsClientStream : SslClientStream
{
	private HttpWebRequest _request;

	private int _status;

	public bool TrustFailure => false;

	public HttpsClientStream(Stream stream, X509CertificateCollection clientCertificates, HttpWebRequest request, byte[] buffer)
		: base(null, null, ownsStream: false)
	{
	}

	internal override bool RaiseServerCertificateValidation(X509Certificate certificate, int[] certificateErrors)
	{
		return false;
	}
}

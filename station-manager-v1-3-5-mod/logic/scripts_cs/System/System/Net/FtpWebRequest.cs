using System.Net.Security;

namespace System.Net;

public sealed class FtpWebRequest : WebRequest
{
	private Uri requestUri;

	private IWebProxy proxy;

	private int timeout;

	private int rwTimeout;

	private bool binary;

	private bool usePassive;

	private string method;

	private object locker;

	private static readonly string[] supportedCommands;

	private RemoteCertificateValidationCallback callback;

	internal FtpWebRequest(Uri uri)
	{
	}
}

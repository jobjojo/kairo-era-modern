using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Mono.Security.X509;

namespace Mono.Security.Protocol.Tls;

public class SslClientStream : SslStreamBase
{
	private CertificateValidationCallback m_ServerCertValidation;

	private CertificateSelectionCallback m_ClientCertSelection;

	private PrivateKeySelectionCallback m_PrivateKeySelection;

	private CertificateValidationCallback2 m_ServerCertValidation2;

	internal Stream InputBuffer => null;

	public System.Security.Cryptography.X509Certificates.X509CertificateCollection ClientCertificates => null;

	public System.Security.Cryptography.X509Certificates.X509Certificate SelectedClientCertificate => null;

	public CertificateValidationCallback ServerCertValidationDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CertificateSelectionCallback ClientCertSelectionDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public PrivateKeySelectionCallback PrivateKeyCertSelectionDelegate
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal override bool HaveRemoteValidation2Callback => false;

	internal event CertificateValidationCallback ServerCertValidation
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
		}
	}

	internal event CertificateSelectionCallback ClientCertSelection
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
		}
	}

	internal event PrivateKeySelectionCallback PrivateKeySelection
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
		}
	}

	public event CertificateValidationCallback2 ServerCertValidation2
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
		}
	}

	public SslClientStream(Stream stream, string targetHost, bool ownsStream)
		: base(null, ownsStream: false)
	{
	}

	public SslClientStream(Stream stream, string targetHost, System.Security.Cryptography.X509Certificates.X509Certificate clientCertificate)
		: base(null, ownsStream: false)
	{
	}

	public SslClientStream(Stream stream, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates)
		: base(null, ownsStream: false)
	{
	}

	public SslClientStream(Stream stream, string targetHost, bool ownsStream, SecurityProtocolType securityProtocolType)
		: base(null, ownsStream: false)
	{
	}

	public SslClientStream(Stream stream, string targetHost, bool ownsStream, SecurityProtocolType securityProtocolType, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates)
		: base(null, ownsStream: false)
	{
	}

	~SslClientStream()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	internal override IAsyncResult OnBeginNegotiateHandshake(AsyncCallback callback, object state)
	{
		return null;
	}

	private void SafeReceiveRecord(Stream s)
	{
	}

	internal override void OnNegotiateHandshakeCallback(IAsyncResult asyncResult)
	{
	}

	internal override System.Security.Cryptography.X509Certificates.X509Certificate OnLocalCertificateSelection(System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection serverRequestedCertificates)
	{
		return null;
	}

	internal override ValidationResult OnRemoteCertificateValidation2(Mono.Security.X509.X509CertificateCollection collection)
	{
		return null;
	}

	internal override bool OnRemoteCertificateValidation(System.Security.Cryptography.X509Certificates.X509Certificate certificate, int[] errors)
	{
		return false;
	}

	internal virtual bool RaiseServerCertificateValidation(System.Security.Cryptography.X509Certificates.X509Certificate certificate, int[] certificateErrors)
	{
		return false;
	}

	internal virtual ValidationResult RaiseServerCertificateValidation2(Mono.Security.X509.X509CertificateCollection collection)
	{
		return null;
	}

	internal System.Security.Cryptography.X509Certificates.X509Certificate RaiseClientCertificateSelection(System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection serverRequestedCertificates)
	{
		return null;
	}

	internal override AsymmetricAlgorithm OnLocalPrivateKeySelection(System.Security.Cryptography.X509Certificates.X509Certificate certificate, string targetHost)
	{
		return null;
	}

	internal AsymmetricAlgorithm RaisePrivateKeySelection(System.Security.Cryptography.X509Certificates.X509Certificate certificate, string targetHost)
	{
		return null;
	}
}

using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Mono.Security.X509;

namespace Mono.Security.Protocol.Tls;

public abstract class SslStreamBase : Stream, IDisposable
{
	private class InternalAsyncResult : IAsyncResult
	{
		private object locker;

		private AsyncCallback _userCallback;

		private object _userState;

		private Exception _asyncException;

		private ManualResetEvent handle;

		private bool completed;

		private int _bytesRead;

		private bool _fromWrite;

		private bool _proceedAfterHandshake;

		private byte[] _buffer;

		private int _offset;

		private int _count;

		public bool ProceedAfterHandshake => false;

		public bool FromWrite => false;

		public byte[] Buffer => null;

		public int Offset => 0;

		public int Count => 0;

		public int BytesRead => 0;

		public object AsyncState => null;

		public Exception AsyncException => null;

		public bool CompletedWithError => false;

		public WaitHandle AsyncWaitHandle => null;

		public bool IsCompleted => false;

		public InternalAsyncResult(AsyncCallback userCallback, object userState, byte[] buffer, int offset, int count, bool fromWrite, bool proceedAfterHandshake)
		{
		}

		private void SetComplete(Exception ex, int bytesRead)
		{
		}

		public void SetComplete(Exception ex)
		{
		}

		public void SetComplete(int bytesRead)
		{
		}

		public void SetComplete()
		{
		}
	}

	private const int WaitTimeOut = 300000;

	private static ManualResetEvent record_processing;

	internal Stream innerStream;

	internal MemoryStream inputBuffer;

	internal Context context;

	internal RecordProtocol protocol;

	internal bool ownsStream;

	private bool disposed;

	private bool checkCertRevocationStatus;

	private object negotiate;

	private object read;

	private object write;

	private ManualResetEvent negotiationComplete;

	private byte[] recbuf;

	private MemoryStream recordStream;

	internal bool MightNeedHandshake => false;

	internal abstract bool HaveRemoteValidation2Callback { get; }

	public bool CheckCertRevocationStatus
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CipherAlgorithmType CipherAlgorithm => CipherAlgorithmType.Des;

	public int CipherStrength => 0;

	public HashAlgorithmType HashAlgorithm => HashAlgorithmType.Md5;

	public int HashStrength => 0;

	public int KeyExchangeStrength => 0;

	public ExchangeAlgorithmType KeyExchangeAlgorithm => ExchangeAlgorithmType.DiffieHellman;

	public SecurityProtocolType SecurityProtocol => (SecurityProtocolType)0;

	public System.Security.Cryptography.X509Certificates.X509Certificate ServerCertificate => null;

	internal Mono.Security.X509.X509CertificateCollection ServerCertificates => null;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length => 0L;

	public override long Position
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	protected SslStreamBase(Stream stream, bool ownsStream)
	{
	}

	private void AsyncHandshakeCallback(IAsyncResult asyncResult)
	{
	}

	internal void NegotiateHandshake()
	{
	}

	internal abstract IAsyncResult OnBeginNegotiateHandshake(AsyncCallback callback, object state);

	internal abstract void OnNegotiateHandshakeCallback(IAsyncResult asyncResult);

	internal abstract System.Security.Cryptography.X509Certificates.X509Certificate OnLocalCertificateSelection(System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection serverRequestedCertificates);

	internal abstract bool OnRemoteCertificateValidation(System.Security.Cryptography.X509Certificates.X509Certificate certificate, int[] errors);

	internal abstract ValidationResult OnRemoteCertificateValidation2(Mono.Security.X509.X509CertificateCollection collection);

	internal abstract AsymmetricAlgorithm OnLocalPrivateKeySelection(System.Security.Cryptography.X509Certificates.X509Certificate certificate, string targetHost);

	internal System.Security.Cryptography.X509Certificates.X509Certificate RaiseLocalCertificateSelection(System.Security.Cryptography.X509Certificates.X509CertificateCollection certificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection requestedCertificates)
	{
		return null;
	}

	internal bool RaiseRemoteCertificateValidation(System.Security.Cryptography.X509Certificates.X509Certificate certificate, int[] errors)
	{
		return false;
	}

	internal ValidationResult RaiseRemoteCertificateValidation2(Mono.Security.X509.X509CertificateCollection collection)
	{
		return null;
	}

	internal AsymmetricAlgorithm RaiseLocalPrivateKeySelection(System.Security.Cryptography.X509Certificates.X509Certificate certificate, string targetHost)
	{
		return null;
	}

	private bool BeginNegotiateHandshake(InternalAsyncResult asyncResult)
	{
		return false;
	}

	private void EndNegotiateHandshake(InternalAsyncResult asyncResult)
	{
	}

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	private void InternalBeginRead(InternalAsyncResult asyncResult)
	{
	}

	private void InternalReadCallback(IAsyncResult result)
	{
	}

	private void InternalBeginWrite(InternalAsyncResult asyncResult)
	{
	}

	private void InternalWriteCallback(IAsyncResult ar)
	{
	}

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
	{
		return null;
	}

	public override int EndRead(IAsyncResult asyncResult)
	{
		return 0;
	}

	public override void EndWrite(IAsyncResult asyncResult)
	{
	}

	public override void Close()
	{
	}

	public override void Flush()
	{
	}

	public int Read(byte[] buffer)
	{
		return 0;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return 0;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return 0L;
	}

	public override void SetLength(long value)
	{
	}

	public void Write(byte[] buffer)
	{
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
	}

	~SslStreamBase()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void resetBuffer()
	{
	}

	internal void checkDisposed()
	{
	}
}

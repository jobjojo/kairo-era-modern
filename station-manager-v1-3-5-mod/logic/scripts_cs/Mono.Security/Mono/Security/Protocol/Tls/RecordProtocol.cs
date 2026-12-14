using System;
using System.IO;
using System.Threading;
using Mono.Security.Protocol.Tls.Handshake;

namespace Mono.Security.Protocol.Tls;

internal abstract class RecordProtocol
{
	private class ReceiveRecordAsyncResult : IAsyncResult
	{
		private object locker;

		private AsyncCallback _userCallback;

		private object _userState;

		private Exception _asyncException;

		private ManualResetEvent handle;

		private byte[] _resultingBuffer;

		private Stream _record;

		private bool completed;

		private byte[] _initialBuffer;

		public Stream Record => null;

		public byte[] ResultingBuffer => null;

		public byte[] InitialBuffer => null;

		public object AsyncState => null;

		public Exception AsyncException => null;

		public bool CompletedWithError => false;

		public WaitHandle AsyncWaitHandle => null;

		public bool IsCompleted => false;

		public ReceiveRecordAsyncResult(AsyncCallback userCallback, object userState, byte[] initialBuffer, Stream record)
		{
		}

		private void SetComplete(Exception ex, byte[] resultingBuffer)
		{
		}

		public void SetComplete(Exception ex)
		{
		}

		public void SetComplete(byte[] resultingBuffer)
		{
		}
	}

	private class SendRecordAsyncResult : IAsyncResult
	{
		private object locker;

		private AsyncCallback _userCallback;

		private object _userState;

		private Exception _asyncException;

		private ManualResetEvent handle;

		private HandshakeMessage _message;

		private bool completed;

		public HandshakeMessage Message => null;

		public object AsyncState => null;

		public Exception AsyncException => null;

		public bool CompletedWithError => false;

		public WaitHandle AsyncWaitHandle => null;

		public bool IsCompleted => false;

		public SendRecordAsyncResult(AsyncCallback userCallback, object userState, HandshakeMessage message)
		{
		}

		public void SetComplete(Exception ex)
		{
		}

		public void SetComplete()
		{
		}
	}

	private static ManualResetEvent record_processing;

	protected Stream innerStream;

	protected Context context;

	public Context Context => null;

	public RecordProtocol(Stream innerStream, Context context)
	{
	}

	public virtual void SendRecord(HandshakeType type)
	{
	}

	protected abstract void ProcessHandshakeMessage(TlsStream handMsg);

	protected virtual void ProcessChangeCipherSpec()
	{
	}

	public virtual HandshakeMessage GetMessage(HandshakeType type)
	{
		return null;
	}

	public IAsyncResult BeginReceiveRecord(Stream record, AsyncCallback callback, object state)
	{
		return null;
	}

	private void InternalReceiveRecordCallback(IAsyncResult asyncResult)
	{
	}

	public byte[] EndReceiveRecord(IAsyncResult asyncResult)
	{
		return null;
	}

	public byte[] ReceiveRecord(Stream record)
	{
		return null;
	}

	private byte[] ReadRecordBuffer(int contentType, Stream record)
	{
		return null;
	}

	private byte[] ReadClientHelloV2(Stream record)
	{
		return null;
	}

	private byte[] ReadStandardRecordBuffer(Stream record)
	{
		return null;
	}

	private void ProcessAlert(AlertLevel alertLevel, AlertDescription alertDesc)
	{
	}

	public void SendAlert(AlertDescription description)
	{
	}

	public void SendAlert(AlertLevel level, AlertDescription description)
	{
	}

	public void SendAlert(Alert alert)
	{
	}

	public void SendChangeCipherSpec()
	{
	}

	public IAsyncResult BeginSendRecord(HandshakeType handshakeType, AsyncCallback callback, object state)
	{
		return null;
	}

	private void InternalSendRecordCallback(IAsyncResult ar)
	{
	}

	public IAsyncResult BeginSendRecord(ContentType contentType, byte[] recordData, AsyncCallback callback, object state)
	{
		return null;
	}

	public void EndSendRecord(IAsyncResult asyncResult)
	{
	}

	public void SendRecord(ContentType contentType, byte[] recordData)
	{
	}

	public byte[] EncodeRecord(ContentType contentType, byte[] recordData)
	{
		return null;
	}

	public byte[] EncodeRecord(ContentType contentType, byte[] recordData, int offset, int count)
	{
		return null;
	}

	private byte[] encryptRecordFragment(ContentType contentType, byte[] fragment)
	{
		return null;
	}

	private byte[] decryptRecordFragment(ContentType contentType, byte[] fragment)
	{
		return null;
	}

	private bool Compare(byte[] array1, byte[] array2)
	{
		return false;
	}

	private void ProcessCipherSpecV2Buffer(SecurityProtocolType protocol, byte[] buffer)
	{
	}

	private CipherSuite MapV2CipherCode(string prefix, int code)
	{
		return null;
	}
}

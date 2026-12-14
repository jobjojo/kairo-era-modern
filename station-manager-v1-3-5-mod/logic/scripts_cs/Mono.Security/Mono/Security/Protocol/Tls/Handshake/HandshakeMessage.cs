namespace Mono.Security.Protocol.Tls.Handshake;

internal abstract class HandshakeMessage : TlsStream
{
	private Context context;

	private HandshakeType handshakeType;

	private ContentType contentType;

	private byte[] cache;

	public Context Context => null;

	public HandshakeType HandshakeType => HandshakeType.HelloRequest;

	public ContentType ContentType => (ContentType)0;

	public HandshakeMessage(Context context, HandshakeType handshakeType)
	{
	}

	public HandshakeMessage(Context context, HandshakeType handshakeType, ContentType contentType)
	{
	}

	public HandshakeMessage(Context context, HandshakeType handshakeType, byte[] data)
	{
	}

	protected abstract void ProcessAsTls1();

	protected abstract void ProcessAsSsl3();

	public void Process()
	{
	}

	public virtual void Update()
	{
	}

	public virtual byte[] EncodeMessage()
	{
		return null;
	}

	public static bool Compare(byte[] buffer1, byte[] buffer2)
	{
		return false;
	}
}

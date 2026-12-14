namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerFinished : HandshakeMessage
{
	private static byte[] Ssl3Marker;

	public TlsServerFinished(Context context, byte[] buffer)
		: base(null, HandshakeType.HelloRequest)
	{
	}

	public override void Update()
	{
	}

	protected override void ProcessAsSsl3()
	{
	}

	protected override void ProcessAsTls1()
	{
	}
}

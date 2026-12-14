namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsClientFinished : HandshakeMessage
{
	private static byte[] Ssl3Marker;

	public TlsClientFinished(Context context)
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

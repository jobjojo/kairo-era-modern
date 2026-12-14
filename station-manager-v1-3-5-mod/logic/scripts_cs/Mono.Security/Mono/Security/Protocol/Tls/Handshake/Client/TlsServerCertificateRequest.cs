namespace Mono.Security.Protocol.Tls.Handshake.Client;

internal class TlsServerCertificateRequest : HandshakeMessage
{
	private ClientCertificateType[] certificateTypes;

	private string[] distinguisedNames;

	public TlsServerCertificateRequest(Context context, byte[] buffer)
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

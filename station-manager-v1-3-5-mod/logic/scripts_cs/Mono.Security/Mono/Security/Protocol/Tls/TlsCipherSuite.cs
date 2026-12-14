namespace Mono.Security.Protocol.Tls;

internal class TlsCipherSuite : CipherSuite
{
	private byte[] header;

	private object headerLock;

	public TlsCipherSuite(short code, string name, CipherAlgorithmType cipherAlgorithmType, HashAlgorithmType hashAlgorithmType, ExchangeAlgorithmType exchangeAlgorithmType, bool exportable, bool blockMode, byte keyMaterialSize, byte expandedKeyMaterialSize, short effectiveKeyBytes, byte ivSize, byte blockSize)
		: base(0, null, CipherAlgorithmType.Des, HashAlgorithmType.Md5, ExchangeAlgorithmType.DiffieHellman, exportable: false, blockMode: false, 0, 0, 0, 0, 0)
	{
	}

	public override byte[] ComputeServerRecordMAC(ContentType contentType, byte[] fragment)
	{
		return null;
	}

	public override byte[] ComputeClientRecordMAC(ContentType contentType, byte[] fragment)
	{
		return null;
	}

	public override void ComputeMasterSecret(byte[] preMasterSecret)
	{
	}

	public override void ComputeKeys()
	{
	}
}

namespace Mono.Security.Protocol.Tls;

internal class SslCipherSuite : CipherSuite
{
	private byte[] pad1;

	private byte[] pad2;

	private byte[] header;

	public SslCipherSuite(short code, string name, CipherAlgorithmType cipherAlgorithmType, HashAlgorithmType hashAlgorithmType, ExchangeAlgorithmType exchangeAlgorithmType, bool exportable, bool blockMode, byte keyMaterialSize, byte expandedKeyMaterialSize, short effectiveKeyBytes, byte ivSize, byte blockSize)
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

	private byte[] prf(byte[] secret, string label, byte[] random)
	{
		return null;
	}
}

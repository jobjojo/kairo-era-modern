using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls;

internal class SslHandshakeHash : HashAlgorithm
{
	private HashAlgorithm md5;

	private HashAlgorithm sha;

	private bool hashing;

	private byte[] secret;

	private byte[] innerPadMD5;

	private byte[] outerPadMD5;

	private byte[] innerPadSHA;

	private byte[] outerPadSHA;

	public SslHandshakeHash(byte[] secret)
	{
	}

	public override void Initialize()
	{
	}

	protected override byte[] HashFinal()
	{
		return null;
	}

	protected override void HashCore(byte[] array, int ibStart, int cbSize)
	{
	}

	public byte[] CreateSignature(RSA rsa)
	{
		return null;
	}

	private void initializePad()
	{
	}
}

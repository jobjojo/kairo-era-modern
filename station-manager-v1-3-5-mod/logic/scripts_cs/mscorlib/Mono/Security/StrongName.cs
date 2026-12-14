using System.Security.Cryptography;

namespace Mono.Security;

internal sealed class StrongName
{
	private RSA rsa;

	private byte[] publicKey;

	private byte[] keyToken;

	private string tokenAlgorithm;

	private static object lockObject;

	private static bool initialized;

	public byte[] PublicKey => null;

	public byte[] PublicKeyToken => null;

	public string TokenAlgorithm => null;
}

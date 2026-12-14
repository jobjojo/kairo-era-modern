using System.IO;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography;

public sealed class RSACryptoServiceProvider : RSA, ICspAsymmetricAlgorithm
{
	private const int PROV_RSA_FULL = 1;

	private KeyPairPersistence store;

	private bool persistKey;

	private bool persisted;

	private bool privateKeyExportable;

	private bool m_disposed;

	private RSAManaged rsa;

	private static bool useMachineKeyStore;

	public static bool UseMachineKeyStore
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string KeyExchangeAlgorithm => null;

	public override int KeySize => 0;

	public bool PersistKeyInCsp
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool PublicOnly => false;

	public override string SignatureAlgorithm => null;

	[MonoTODO]
	public CspKeyContainerInfo CspKeyContainerInfo => null;

	public RSACryptoServiceProvider()
	{
	}

	public RSACryptoServiceProvider(CspParameters parameters)
	{
	}

	public RSACryptoServiceProvider(int dwKeySize)
	{
	}

	public RSACryptoServiceProvider(int dwKeySize, CspParameters parameters)
	{
	}

	private void Common(int dwKeySize, CspParameters p)
	{
	}

	~RSACryptoServiceProvider()
	{
	}

	public byte[] Decrypt(byte[] rgb, bool fOAEP)
	{
		return null;
	}

	public override byte[] DecryptValue(byte[] rgb)
	{
		return null;
	}

	public byte[] Encrypt(byte[] rgb, bool fOAEP)
	{
		return null;
	}

	public override byte[] EncryptValue(byte[] rgb)
	{
		return null;
	}

	public override RSAParameters ExportParameters(bool includePrivateParameters)
	{
		return default;
	}

	public override void ImportParameters(RSAParameters parameters)
	{
	}

	private HashAlgorithm GetHash(object halg)
	{
		return null;
	}

	public byte[] SignData(byte[] buffer, object halg)
	{
		return null;
	}

	public byte[] SignData(Stream inputStream, object halg)
	{
		return null;
	}

	public byte[] SignData(byte[] buffer, int offset, int count, object halg)
	{
		return null;
	}

	private string GetHashNameFromOID(string oid)
	{
		return null;
	}

	public byte[] SignHash(byte[] rgbHash, string str)
	{
		return null;
	}

	public bool VerifyData(byte[] buffer, object halg, byte[] signature)
	{
		return false;
	}

	public bool VerifyHash(byte[] rgbHash, string str, byte[] rgbSignature)
	{
		return false;
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void OnKeyGenerated(object sender, EventArgs e)
	{
	}

	public byte[] ExportCspBlob(bool includePrivateParameters)
	{
		return null;
	}

	public void ImportCspBlob(byte[] keyBlob)
	{
	}
}

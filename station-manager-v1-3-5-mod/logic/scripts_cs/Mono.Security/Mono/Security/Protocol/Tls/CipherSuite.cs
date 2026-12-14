using System.Security.Cryptography;

namespace Mono.Security.Protocol.Tls;

internal abstract class CipherSuite
{
	public static byte[] EmptyArray;

	private short code;

	private string name;

	private CipherAlgorithmType cipherAlgorithmType;

	private HashAlgorithmType hashAlgorithmType;

	private ExchangeAlgorithmType exchangeAlgorithmType;

	private bool isExportable;

	private CipherMode cipherMode;

	private byte keyMaterialSize;

	private int keyBlockSize;

	private byte expandedKeyMaterialSize;

	private short effectiveKeyBits;

	private byte ivSize;

	private byte blockSize;

	private Context context;

	private SymmetricAlgorithm encryptionAlgorithm;

	private ICryptoTransform encryptionCipher;

	private SymmetricAlgorithm decryptionAlgorithm;

	private ICryptoTransform decryptionCipher;

	private KeyedHashAlgorithm clientHMAC;

	private KeyedHashAlgorithm serverHMAC;

	protected ICryptoTransform EncryptionCipher => null;

	protected ICryptoTransform DecryptionCipher => null;

	protected KeyedHashAlgorithm ClientHMAC => null;

	protected KeyedHashAlgorithm ServerHMAC => null;

	public CipherAlgorithmType CipherAlgorithmType => CipherAlgorithmType.Des;

	public string HashAlgorithmName => null;

	public HashAlgorithmType HashAlgorithmType => HashAlgorithmType.Md5;

	public int HashSize => 0;

	public ExchangeAlgorithmType ExchangeAlgorithmType => ExchangeAlgorithmType.DiffieHellman;

	public CipherMode CipherMode => (CipherMode)0;

	public short Code => 0;

	public string Name => null;

	public bool IsExportable => false;

	public byte KeyMaterialSize => 0;

	public int KeyBlockSize => 0;

	public byte ExpandedKeyMaterialSize => 0;

	public short EffectiveKeyBits => 0;

	public byte IvSize => 0;

	public Context Context
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public CipherSuite(short code, string name, CipherAlgorithmType cipherAlgorithmType, HashAlgorithmType hashAlgorithmType, ExchangeAlgorithmType exchangeAlgorithmType, bool exportable, bool blockMode, byte keyMaterialSize, byte expandedKeyMaterialSize, short effectiveKeyBits, byte ivSize, byte blockSize)
	{
	}

	internal void Write(byte[] array, int offset, short value)
	{
	}

	internal void Write(byte[] array, int offset, ulong value)
	{
	}

	public void InitializeCipher()
	{
	}

	public byte[] EncryptRecord(byte[] fragment, byte[] mac)
	{
		return null;
	}

	public void DecryptRecord(byte[] fragment, out byte[] dcrFragment, out byte[] dcrMAC)
	{
		dcrFragment = null;
		dcrMAC = null;
	}

	public abstract byte[] ComputeClientRecordMAC(ContentType contentType, byte[] fragment);

	public abstract byte[] ComputeServerRecordMAC(ContentType contentType, byte[] fragment);

	public abstract void ComputeMasterSecret(byte[] preMasterSecret);

	public abstract void ComputeKeys();

	public byte[] CreatePremasterSecret()
	{
		return null;
	}

	public byte[] PRF(byte[] secret, string label, byte[] data, int length)
	{
		return null;
	}

	public byte[] Expand(string hashName, byte[] secret, byte[] seed, int length)
	{
		return null;
	}

	private void createEncryptionCipher()
	{
	}

	private void createDecryptionCipher()
	{
	}
}

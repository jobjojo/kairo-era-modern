namespace System.Security.Cryptography;

public abstract class SymmetricAlgorithm : IDisposable
{
	protected int BlockSizeValue;

	protected byte[] IVValue;

	protected int KeySizeValue;

	protected byte[] KeyValue;

	protected KeySizes[] LegalBlockSizesValue;

	protected KeySizes[] LegalKeySizesValue;

	protected int FeedbackSizeValue;

	protected CipherMode ModeValue;

	protected PaddingMode PaddingValue;

	private bool m_disposed;

	public virtual int BlockSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual int FeedbackSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual byte[] IV
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual byte[] Key
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual int KeySize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public virtual KeySizes[] LegalBlockSizes => null;

	public virtual KeySizes[] LegalKeySizes => null;

	public virtual CipherMode Mode
	{
		get
		{
			return (CipherMode)0;
		}
		set
		{
		}
	}

	public virtual PaddingMode Padding
	{
		get
		{
			return (PaddingMode)0;
		}
		set
		{
		}
	}

	void IDisposable.Dispose()
	{
	}

	~SymmetricAlgorithm()
	{
	}

	public void Clear()
	{
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	public virtual ICryptoTransform CreateDecryptor()
	{
		return null;
	}

	public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV);

	public virtual ICryptoTransform CreateEncryptor()
	{
		return null;
	}

	public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV);

	public abstract void GenerateIV();

	public abstract void GenerateKey();

	public bool ValidKeySize(int bitLength)
	{
		return false;
	}

	public static SymmetricAlgorithm Create()
	{
		return null;
	}

	public static SymmetricAlgorithm Create(string algName)
	{
		return null;
	}
}

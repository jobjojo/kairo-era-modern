using Mono.Security.Cryptography;

namespace System.Security.Cryptography;

public class MACTripleDES : KeyedHashAlgorithm
{
	private TripleDES tdes;

	private MACAlgorithm mac;

	private bool m_disposed;

	public PaddingMode Padding
	{
		get
		{
			return (PaddingMode)0;
		}
		set
		{
		}
	}

	public MACTripleDES()
	{
	}

	public MACTripleDES(byte[] rgbKey)
	{
	}

	public MACTripleDES(string strTripleDES, byte[] rgbKey)
	{
	}

	private void Setup(string strTripleDES, byte[] rgbKey)
	{
	}

	~MACTripleDES()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void Initialize()
	{
	}

	protected override void HashCore(byte[] rgbData, int ibStart, int cbSize)
	{
	}

	protected override byte[] HashFinal()
	{
		return null;
	}
}

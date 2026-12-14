namespace System.Security.Cryptography;

public class SignatureDescription
{
	private string _DeformatterAlgorithm;

	private string _DigestAlgorithm;

	private string _FormatterAlgorithm;

	private string _KeyAlgorithm;

	public string DeformatterAlgorithm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string DigestAlgorithm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string FormatterAlgorithm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string KeyAlgorithm
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SignatureDescription()
	{
	}

	public SignatureDescription(SecurityElement el)
	{
	}

	public virtual AsymmetricSignatureDeformatter CreateDeformatter(AsymmetricAlgorithm key)
	{
		return null;
	}

	public virtual HashAlgorithm CreateDigest()
	{
		return null;
	}

	public virtual AsymmetricSignatureFormatter CreateFormatter(AsymmetricAlgorithm key)
	{
		return null;
	}
}

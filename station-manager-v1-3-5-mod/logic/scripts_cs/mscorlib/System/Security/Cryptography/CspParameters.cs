using System.Security.AccessControl;

namespace System.Security.Cryptography;

public sealed class CspParameters
{
	private CspProviderFlags _Flags;

	public string KeyContainerName;

	public int KeyNumber;

	public string ProviderName;

	public int ProviderType;

	private SecureString _password;

	private IntPtr _windowHandle;

	public CspProviderFlags Flags
	{
		get
		{
			return CspProviderFlags.NoFlags;
		}
		set
		{
		}
	}

	[MonoTODO]
	public CryptoKeySecurity CryptoKeySecurity
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SecureString KeyPassword
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public IntPtr ParentWindowHandle
	{
		get
		{
			return (IntPtr)0;
		}
		set
		{
		}
	}

	public CspParameters()
	{
	}

	public CspParameters(int dwTypeIn)
	{
	}

	public CspParameters(int dwTypeIn, string strProviderNameIn)
	{
	}

	public CspParameters(int dwTypeIn, string strProviderNameIn, string strContainerNameIn)
	{
	}

	public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, IntPtr parentWindowHandle)
	{
	}

	public CspParameters(int providerType, string providerName, string keyContainerName, CryptoKeySecurity cryptoKeySecurity, SecureString keyPassword)
	{
	}
}

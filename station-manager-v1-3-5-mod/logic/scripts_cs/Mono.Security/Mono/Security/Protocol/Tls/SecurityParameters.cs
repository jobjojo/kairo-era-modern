namespace Mono.Security.Protocol.Tls;

internal class SecurityParameters
{
	private CipherSuite cipher;

	private byte[] clientWriteMAC;

	private byte[] serverWriteMAC;

	public CipherSuite Cipher
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ClientWriteMAC
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public byte[] ServerWriteMAC
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void Clear()
	{
	}
}

namespace System.Security.Cryptography;

public class PKCS1MaskGenerationMethod : MaskGenerationMethod
{
	private string hashName;

	public string HashName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override byte[] GenerateMask(byte[] rgbSeed, int cbReturn)
	{
		return null;
	}
}

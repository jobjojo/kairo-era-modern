namespace System.Text;

[Serializable]
public sealed class DecoderFallbackException : ArgumentException
{
	private byte[] bytes_unknown;

	private int index;

	public DecoderFallbackException()
	{
	}

	public DecoderFallbackException(string message)
	{
	}

	public DecoderFallbackException(string message, byte[] bytesUnknown, int index)
	{
	}
}

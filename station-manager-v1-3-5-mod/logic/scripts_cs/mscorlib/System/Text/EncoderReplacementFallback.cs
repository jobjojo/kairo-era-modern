namespace System.Text;

[Serializable]
public sealed class EncoderReplacementFallback : EncoderFallback
{
	private string replacement;

	public string DefaultString => null;

	public EncoderReplacementFallback()
	{
	}

	[MonoTODO]
	public EncoderReplacementFallback(string replacement)
	{
	}

	public override EncoderFallbackBuffer CreateFallbackBuffer()
	{
		return null;
	}

	public override bool Equals(object value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

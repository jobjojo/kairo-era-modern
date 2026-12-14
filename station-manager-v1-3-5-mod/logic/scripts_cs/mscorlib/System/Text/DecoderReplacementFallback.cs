namespace System.Text;

[Serializable]
public sealed class DecoderReplacementFallback : DecoderFallback
{
	private string replacement;

	public string DefaultString => null;

	public DecoderReplacementFallback()
	{
	}

	[MonoTODO]
	public DecoderReplacementFallback(string replacement)
	{
	}

	public override DecoderFallbackBuffer CreateFallbackBuffer()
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

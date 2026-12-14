namespace System.Net.Cache;

public class RequestCachePolicy
{
	private RequestCacheLevel m_Level;

	public RequestCacheLevel Level => RequestCacheLevel.Default;

	public RequestCachePolicy(RequestCacheLevel level)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

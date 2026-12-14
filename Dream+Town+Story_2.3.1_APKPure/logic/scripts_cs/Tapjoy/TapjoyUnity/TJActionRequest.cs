namespace TapjoyUnity;

public sealed class TJActionRequest
{
	public string requestID;

	public string token;

	~TJActionRequest()
	{
	}

	internal TJActionRequest(string requestID, string token)
	{
	}

	public void Completed()
	{
	}

	public void Cancelled()
	{
	}
}

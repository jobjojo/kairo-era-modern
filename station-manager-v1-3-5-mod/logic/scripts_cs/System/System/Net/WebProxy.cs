using System.Collections;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public class WebProxy : ISerializable, IWebProxy
{
	private Uri address;

	private bool bypassOnLocal;

	private ArrayList bypassList;

	private ICredentials credentials;

	private bool useDefaultCredentials;

	[System.MonoTODO]
	public bool UseDefaultCredentials => false;

	public WebProxy()
	{
	}

	public WebProxy(Uri address, bool bypassOnLocal, string[] bypassList, ICredentials credentials)
	{
	}

	protected WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	public Uri GetProxy(Uri destination)
	{
		return null;
	}

	public bool IsBypassed(Uri host)
	{
		return false;
	}

	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	private void CheckBypassList()
	{
	}
}

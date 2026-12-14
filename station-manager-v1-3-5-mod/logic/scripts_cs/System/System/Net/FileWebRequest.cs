using System.IO;
using System.Runtime.Serialization;

namespace System.Net;

[Serializable]
public class FileWebRequest : WebRequest, ISerializable
{
	private Uri uri;

	private WebHeaderCollection webHeaders;

	private string connectionGroup;

	private long contentLength;

	private FileAccess fileAccess;

	private string method;

	private IWebProxy proxy;

	private bool preAuthenticate;

	private int timeout;

	internal FileWebRequest(Uri uri)
	{
	}

	[Obsolete]
	protected FileWebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}

	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
	{
	}
}

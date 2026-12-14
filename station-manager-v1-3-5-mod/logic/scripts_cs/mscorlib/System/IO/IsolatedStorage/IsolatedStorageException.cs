using System.Runtime.Serialization;

namespace System.IO.IsolatedStorage;

[Serializable]
public class IsolatedStorageException : Exception
{
	public IsolatedStorageException()
	{
	}

	public IsolatedStorageException(string message)
	{
	}

	protected IsolatedStorageException(SerializationInfo info, StreamingContext context)
	{
	}
}

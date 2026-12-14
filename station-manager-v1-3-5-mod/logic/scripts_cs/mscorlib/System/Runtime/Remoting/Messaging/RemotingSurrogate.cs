using System.Runtime.Serialization;

namespace System.Runtime.Remoting.Messaging;

internal class RemotingSurrogate : ISerializationSurrogate
{
	public virtual object SetObjectData(object obj, SerializationInfo si, StreamingContext sc, ISurrogateSelector selector)
	{
		return null;
	}
}

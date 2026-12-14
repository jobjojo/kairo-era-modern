namespace System.Runtime.Serialization;

public interface ISerializationSurrogate
{
	object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector);
}

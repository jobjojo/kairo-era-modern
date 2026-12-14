using System.Collections;

namespace System.Runtime.Serialization;

internal sealed class SerializationCallbacks
{
	public delegate void CallbackHandler(StreamingContext context);

	private readonly ArrayList onSerializingList;

	private readonly ArrayList onSerializedList;

	private readonly ArrayList onDeserializingList;

	private readonly ArrayList onDeserializedList;

	private static Hashtable cache;

	private static object cache_lock;

	public bool HasDeserializedCallbacks => false;

	public SerializationCallbacks(Type type)
	{
	}

	private static ArrayList GetMethodsByAttribute(Type type, Type attr)
	{
		return null;
	}

	private static void Invoke(ArrayList list, object target, StreamingContext context)
	{
	}

	public void RaiseOnDeserializing(object target, StreamingContext contex)
	{
	}

	public void RaiseOnDeserialized(object target, StreamingContext contex)
	{
	}

	public static SerializationCallbacks GetSerializationCallbacks(Type t)
	{
		return null;
	}
}

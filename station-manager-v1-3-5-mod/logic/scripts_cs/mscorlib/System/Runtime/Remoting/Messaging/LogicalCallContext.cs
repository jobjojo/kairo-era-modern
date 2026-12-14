using System.Collections;
using System.Runtime.Serialization;

namespace System.Runtime.Remoting.Messaging;

[Serializable]
public sealed class LogicalCallContext : ICloneable, ISerializable
{
	private Hashtable _data;

	private CallContextRemotingData _remotingData;

	internal LogicalCallContext()
	{
	}

	internal LogicalCallContext(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public void SetData(string name, object data)
	{
	}

	public object Clone()
	{
		return null;
	}
}

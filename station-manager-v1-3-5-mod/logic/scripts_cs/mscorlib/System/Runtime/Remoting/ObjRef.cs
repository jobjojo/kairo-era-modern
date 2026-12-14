using System.Runtime.Serialization;

namespace System.Runtime.Remoting;

[Serializable]
public class ObjRef : ISerializable, IObjectReference
{
	private IChannelInfo channel_info;

	private string uri;

	private IRemotingTypeInfo typeInfo;

	private IEnvoyInfo envoyInfo;

	private int flags;

	private Type _serverType;

	private static int MarshalledObjectRef;

	private static int WellKnowObjectRef;

	internal bool IsReferenceToWellKnow => false;

	public virtual IChannelInfo ChannelInfo => null;

	public virtual IEnvoyInfo EnvoyInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual IRemotingTypeInfo TypeInfo
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public virtual string URI
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Type ServerType => null;

	public ObjRef()
	{
	}

	protected ObjRef(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual object GetRealObject(StreamingContext context)
	{
		return null;
	}

	internal void UpdateChannelInfo()
	{
	}
}

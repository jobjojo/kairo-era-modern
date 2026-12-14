using System.Reflection;
using System.Runtime.Serialization;

namespace System.Security.Policy;

[Serializable]
public sealed class Hash : ISerializable, IBuiltInEvidence
{
	private Assembly assembly;

	private byte[] data;

	internal Hash()
	{
	}

	internal Hash(SerializationInfo info, StreamingContext context)
	{
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}

	private byte[] GetData()
	{
		return null;
	}
}

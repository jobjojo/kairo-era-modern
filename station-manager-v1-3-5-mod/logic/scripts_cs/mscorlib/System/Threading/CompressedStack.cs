using System.Collections;
using System.Runtime.Serialization;

namespace System.Threading;

[Serializable]
public sealed class CompressedStack : ISerializable
{
	private ArrayList _list;

	internal CompressedStack(int length)
	{
	}

	internal CompressedStack(CompressedStack cs)
	{
	}

	public CompressedStack CreateCopy()
	{
		return null;
	}

	public static CompressedStack Capture()
	{
		return null;
	}

	[MonoTODO]
	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	internal bool IsEmpty()
	{
		return false;
	}
}

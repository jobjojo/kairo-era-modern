using System.Runtime.InteropServices;

namespace System.Runtime.Serialization;

[Serializable]
[StructLayout((LayoutKind)0, Size = 8)]
public struct StreamingContext
{
	private StreamingContextStates state = (StreamingContextStates)0;

	private object additional = null;

	public StreamingContextStates State => (StreamingContextStates)0;

	public StreamingContext(StreamingContextStates state)
	{
	}

	public StreamingContext(StreamingContextStates state, object additional)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

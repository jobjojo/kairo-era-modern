using System.Collections;

namespace System.Runtime.Serialization;

public sealed class SerializationInfoEnumerator : IEnumerator
{
	private IEnumerator enumerator;

	object IEnumerator.Current => null;

	public SerializationEntry Current => default;

	public string Name => null;

	public object Value => null;

	internal SerializationInfoEnumerator(ArrayList list)
	{
	}

	public bool MoveNext()
	{
		return false;
	}

	public void Reset()
	{
	}
}

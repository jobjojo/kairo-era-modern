using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class CaptureCollection : ICollection, IEnumerable
{
	private Capture[] list;

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	internal CaptureCollection(int n)
	{
	}

	internal void SetValue(Capture cap, int i)
	{
	}

	public void CopyTo(Array array, int index)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}
}

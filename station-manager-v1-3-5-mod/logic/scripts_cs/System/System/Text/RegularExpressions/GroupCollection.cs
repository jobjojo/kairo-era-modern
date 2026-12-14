using System.Collections;

namespace System.Text.RegularExpressions;

[Serializable]
public class GroupCollection : ICollection, IEnumerable
{
	private Group[] list;

	private int gap;

	public int Count => 0;

	public bool IsSynchronized => false;

	// C# has no syntax for parameterized property 'Item'.
	public Group get_Item(int i)
	{
		return null;
	}

	// C# has no syntax for parameterized property 'Item'.
	public Group get_Item(string groupName)
	{
		return null;
	}

	public object SyncRoot => null;

	internal GroupCollection(int n, int gap)
	{
	}

	internal void SetValue(Group g, int i)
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

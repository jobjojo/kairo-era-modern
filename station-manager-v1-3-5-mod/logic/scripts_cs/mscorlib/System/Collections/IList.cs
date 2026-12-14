namespace System.Collections;

public interface IList : IEnumerable, ICollection
{
	bool IsFixedSize { get; }

	bool IsReadOnly { get; }

	// C# has no syntax for parameterized property 'Item'.
	object get_Item(int index);

	void set_Item(int index, object value);

	int Add(object value);

	void Clear();

	bool Contains(object value);

	int IndexOf(object value);

	void Insert(int index, object value);

	void Remove(object value);

	void RemoveAt(int index);
}

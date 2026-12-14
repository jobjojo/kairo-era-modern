namespace System.Collections;

public interface IDictionary : IEnumerable, ICollection
{
	// C# has no syntax for parameterized property 'Item'.
	object get_Item(object key);

	void set_Item(object key, object value);

	ICollection Keys { get; }

	void Add(object key, object value);

	bool Contains(object key);

	new IDictionaryEnumerator GetEnumerator();

	void Remove(object key);
}

namespace System.Collections.Generic;

public interface IDictionary<TKey, TValue> : IEnumerable, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>
{
	// C# has no syntax for parameterized property 'Item'.
	TValue get_Item(TKey key);

	void set_Item(TKey key, TValue value);

	ICollection<TKey> Keys { get; }

	ICollection<TValue> Values { get; }

	void Add(TKey key, TValue value);
}

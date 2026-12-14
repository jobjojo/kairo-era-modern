using System.Runtime.Serialization;

namespace System.Collections.Generic;

[Serializable]
public class Dictionary<TKey, TValue> : IEnumerable, ISerializable, ICollection, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IDictionary<TKey, TValue>, IDictionary, IDeserializationCallback
{
	[Serializable]
	private class ShimEnumerator : IEnumerator, IDictionaryEnumerator
	{
		private Enumerator host_enumerator;

		public DictionaryEntry Entry => default;

		public object Key => null;

		public object Value => null;

		public object Current => null;

		public ShimEnumerator(Dictionary<TKey, TValue> host)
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

	[Serializable]
	public struct Enumerator : IEnumerator, IDisposable, IEnumerator<KeyValuePair<TKey, TValue>>, IDictionaryEnumerator
	{
		private Dictionary<TKey, TValue> dictionary = null;

		private int next = 0;

		private int stamp = 0;

		internal KeyValuePair<TKey, TValue> current = default;

		object IEnumerator.Current => null;

		DictionaryEntry IDictionaryEnumerator.Entry => default;

		object IDictionaryEnumerator.Key => null;

		object IDictionaryEnumerator.Value => null;

		public KeyValuePair<TKey, TValue> Current => default;

		internal TKey CurrentKey => default;

		internal TValue CurrentValue => default;

		internal Enumerator(Dictionary<TKey, TValue> dictionary)
		{
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		internal void Reset()
		{
		}

		private void VerifyState()
		{
		}

		private void VerifyCurrent()
		{
		}

		public void Dispose()
		{
		}
	}

	[Serializable]
	public sealed class KeyCollection : IEnumerable, ICollection, ICollection<TKey>, IEnumerable<TKey>
	{
		[Serializable]
		public struct Enumerator : IEnumerator, IDisposable, IEnumerator<TKey>
		{
			private Dictionary<TKey, TValue>.Enumerator host_enumerator = default;

			object IEnumerator.Current => null;

			public TKey Current => default;

			internal Enumerator(Dictionary<TKey, TValue> host)
			{
			}

			void IEnumerator.Reset()
			{
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				return false;
			}
		}

		private Dictionary<TKey, TValue> dictionary;

		bool ICollection<TKey>.IsReadOnly => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public int Count => 0;

		public KeyCollection(Dictionary<TKey, TValue> dictionary)
		{
		}

		void ICollection<TKey>.Add(TKey item)
		{
		}

		void ICollection<TKey>.Clear()
		{
		}

		bool ICollection<TKey>.Contains(TKey item)
		{
			return false;
		}

		bool ICollection<TKey>.Remove(TKey item)
		{
			return false;
		}

		IEnumerator<TKey> IEnumerable<TKey>.GetEnumerator()
		{
			return null;
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void CopyTo(TKey[] array, int index)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}
	}

	[Serializable]
	public sealed class ValueCollection : IEnumerable, ICollection, ICollection<TValue>, IEnumerable<TValue>
	{
		[Serializable]
		public struct Enumerator : IEnumerator, IDisposable, IEnumerator<TValue>
		{
			private Dictionary<TKey, TValue>.Enumerator host_enumerator = default;

			object IEnumerator.Current => null;

			public TValue Current => default;

			internal Enumerator(Dictionary<TKey, TValue> host)
			{
			}

			void IEnumerator.Reset()
			{
			}

			public void Dispose()
			{
			}

			public bool MoveNext()
			{
				return false;
			}
		}

		private Dictionary<TKey, TValue> dictionary;

		bool ICollection<TValue>.IsReadOnly => false;

		bool ICollection.IsSynchronized => false;

		object ICollection.SyncRoot => null;

		public int Count => 0;

		public ValueCollection(Dictionary<TKey, TValue> dictionary)
		{
		}

		void ICollection<TValue>.Add(TValue item)
		{
		}

		void ICollection<TValue>.Clear()
		{
		}

		bool ICollection<TValue>.Contains(TValue item)
		{
			return false;
		}

		bool ICollection<TValue>.Remove(TValue item)
		{
			return false;
		}

		IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
		{
			return null;
		}

		void ICollection.CopyTo(Array array, int index)
		{
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public void CopyTo(TValue[] array, int index)
		{
		}

		public Enumerator GetEnumerator()
		{
			return default;
		}
	}

	private delegate TRet Transform<TRet>(TKey key, TValue value);

	private const int INITIAL_SIZE = 10;

	private const float DEFAULT_LOAD_FACTOR = 0.9f;

	private const int NO_SLOT = -1;

	private const int HASH_FLAG = int.MinValue;

	private int[] table;

	private Link[] linkSlots;

	private TKey[] keySlots;

	private TValue[] valueSlots;

	private int touchedSlots;

	private int emptySlot;

	private int count;

	private int threshold;

	private IEqualityComparer<TKey> hcp;

	private SerializationInfo serialization_info;

	private int generation;

	ICollection<TKey> IDictionary<TKey, TValue>.Keys => null;

	ICollection<TValue> IDictionary<TKey, TValue>.Values => null;

	ICollection IDictionary.Keys => null;

	// C# has no syntax for parameterized property 'System.Collections.IDictionary.Item'.
	object IDictionary.get_Item(object key)
	{
		return null;
	}

	void IDictionary.set_Item(object key, object value)
	{
	}

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => null;

	bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public TValue get_Item(TKey key)
	{
		return default;
	}

	public void set_Item(TKey key, TValue value)
	{
	}

	public KeyCollection Keys => null;

	public ValueCollection Values => null;

	public Dictionary()
	{
	}

	public Dictionary(IEqualityComparer<TKey> comparer)
	{
	}

	public Dictionary(IDictionary<TKey, TValue> dictionary)
	{
	}

	public Dictionary(int capacity)
	{
	}

	public Dictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
	{
	}

	protected Dictionary(SerializationInfo info, StreamingContext context)
	{
	}

	void IDictionary.Add(object key, object value)
	{
	}

	bool IDictionary.Contains(object key)
	{
		return false;
	}

	void IDictionary.Remove(object key)
	{
	}

	void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> keyValuePair)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	bool ICollection<KeyValuePair<TKey, TValue>>.Remove(KeyValuePair<TKey, TValue> keyValuePair)
	{
		return false;
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
	{
		return null;
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return null;
	}

	private void Init(int capacity, IEqualityComparer<TKey> hcp)
	{
	}

	private void InitArrays(int size)
	{
	}

	private void CopyToCheck(Array array, int index)
	{
	}

	private void Do_CopyTo<TRet, TElem>(TElem[] array, int index, Transform<TRet> transform) where TRet : TElem
	{
	}

	private static KeyValuePair<TKey, TValue> make_pair(TKey key, TValue value)
	{
		return default;
	}

	private static TKey pick_key(TKey key, TValue value)
	{
		return default;
	}

	private static TValue pick_value(TKey key, TValue value)
	{
		return default;
	}

	private void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	private void Do_ICollectionCopyTo<TRet>(Array array, int index, Transform<TRet> transform)
	{
	}

	private void Resize()
	{
	}

	public void Add(TKey key, TValue value)
	{
	}

	public void Clear()
	{
	}

	public bool ContainsKey(TKey key)
	{
		return false;
	}

	public bool ContainsValue(TValue value)
	{
		return false;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void OnDeserialization(object sender)
	{
	}

	public bool Remove(TKey key)
	{
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		value = default;
		return false;
	}

	private TKey ToTKey(object key)
	{
		return default;
	}

	private TValue ToTValue(object value)
	{
		return default;
	}

	private bool ContainsKeyValuePair(KeyValuePair<TKey, TValue> pair)
	{
		return false;
	}

	public Enumerator GetEnumerator()
	{
		return default;
	}
}
